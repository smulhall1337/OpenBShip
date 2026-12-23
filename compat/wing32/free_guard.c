/* Makes a second GlobalFree of the same block harmless for the program that loads this library.
 *
 * Classic Battleship frees 30 message buffers when DirectPlay does not start, keeps their addresses, and frees them
 * again when a battle begins. By then Windows may be using that memory, and the game crashes a little later. This keeps
 * a list of what the program itself has freed and passes a free on only if the address was handed out again since.
 * Only the program's own import table in memory is changed. If the list is ever wrong, a block is not freed.
 */
#include <windows.h>
#include <string.h>

typedef struct Node { struct Node *next; void *block; } Node;
static Node *freed[1024];
static HANDLE nodes;
static CRITICAL_SECTION lock;
static HGLOBAL (WINAPI *realAlloc)(UINT, SIZE_T);
static HGLOBAL (WINAPI *realReAlloc)(HGLOBAL, SIZE_T, UINT);
static HGLOBAL (WINAPI *realFree)(HGLOBAL);

static Node **find(void *block)
{
    Node **at = &freed[((DWORD_PTR)block >> 3) % 1024];
    while (*at && (*at)->block != block) at = &(*at)->next;
    return at;
}

static void in_use(void *block)
{
    Node **at = find(block), *gone = *at;
    if (gone) { *at = gone->next; HeapFree(nodes, 0, gone); }
}

static void not_in_use(void *block)
{
    Node **at = find(block);
    if (!*at && (*at = HeapAlloc(nodes, HEAP_ZERO_MEMORY, sizeof **at))) (*at)->block = block;
}

/* The lock is held across the real call, so no other thread can be given the address before it is noted. */
static HGLOBAL WINAPI guardedAlloc(UINT flags, SIZE_T size)
{
    EnterCriticalSection(&lock);
    HGLOBAL block = realAlloc(flags, size); DWORD error = GetLastError();
    if (block) in_use(block);
    LeaveCriticalSection(&lock); SetLastError(error);
    return block;
}

static HGLOBAL WINAPI guardedReAlloc(HGLOBAL old, SIZE_T size, UINT flags)
{
    EnterCriticalSection(&lock);
    HGLOBAL block = realReAlloc(old, size, flags); DWORD error = GetLastError();
    if (block) { if (block != old) not_in_use(old); in_use(block); }
    LeaveCriticalSection(&lock); SetLastError(error);
    return block;
}

static HGLOBAL WINAPI guardedFree(HGLOBAL block)
{
    EnterCriticalSection(&lock);
    HGLOBAL left = NULL; DWORD error = GetLastError();
    if (block && !*find(block)) { left = realFree(block); error = GetLastError(); if (!left) not_in_use(block); }
    LeaveCriticalSection(&lock); SetLastError(error);
    return left;
}

/* Points one import of the program at our function and returns what it pointed at before, or NULL if it has none. */
static void **slot(const char *name)
{
    BYTE *base = (BYTE *)GetModuleHandleA(NULL);
    IMAGE_NT_HEADERS *nt = (IMAGE_NT_HEADERS *)(base + ((IMAGE_DOS_HEADER *)base)->e_lfanew);
    IMAGE_DATA_DIRECTORY *dir = &nt->OptionalHeader.DataDirectory[IMAGE_DIRECTORY_ENTRY_IMPORT];
    if (!dir->VirtualAddress) return NULL;
    for (IMAGE_IMPORT_DESCRIPTOR *d = (IMAGE_IMPORT_DESCRIPTOR *)(base + dir->VirtualAddress); d->Name; d++) {
        if (!d->OriginalFirstThunk || lstrcmpiA((char *)base + d->Name, "kernel32.dll")) continue;
        IMAGE_THUNK_DATA *names = (IMAGE_THUNK_DATA *)(base + d->OriginalFirstThunk), *values = (IMAGE_THUNK_DATA *)(base + d->FirstThunk);
        for (; names->u1.AddressOfData; names++, values++)
            if (!IMAGE_SNAP_BY_ORDINAL(names->u1.Ordinal) && !strcmp((char *)((IMAGE_IMPORT_BY_NAME *)(base + names->u1.AddressOfData))->Name, name))
                return (void **)&values->u1.Function;
    }
    return NULL;
}

static void redirect(void **at, void *to)
{
    DWORD was;
    if (!VirtualProtect(at, sizeof *at, PAGE_READWRITE, &was)) return;
    *at = to; VirtualProtect(at, sizeof *at, was, &was);
}

void free_guard_start(void)
{
    void **a = slot("GlobalAlloc"), **r = slot("GlobalReAlloc"), **f = slot("GlobalFree");
    if (!a || !f || !(nodes = HeapCreate(0, 0, 0))) return;       /* Nothing to guard. */
    InitializeCriticalSection(&lock);
    realAlloc = (HGLOBAL (WINAPI *)(UINT, SIZE_T))*a; realFree = (HGLOBAL (WINAPI *)(HGLOBAL))*f;
    if (r) realReAlloc = (HGLOBAL (WINAPI *)(HGLOBAL, SIZE_T, UINT))*r;
    redirect(a, guardedAlloc); if (r) redirect(r, guardedReAlloc); redirect(f, guardedFree);
}
