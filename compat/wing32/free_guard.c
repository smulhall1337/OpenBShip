/* Makes a second free of the same block harmless for the program that loads this library.
 *
 * Classic Battleship frees 30 message buffers when DirectPlay does not start, keeps their addresses, and frees them
 * again when a battle begins. By then Windows may be using that memory, and the game crashes a little later. Even asking
 * about an old address does damage: before it frees, the game calls GlobalHandle, and Windows then changes four bytes in
 * front of the address, where it expects its own notes about the block.
 *
 * This keeps a list of what the program itself has freed. Until such an address is handed out again, freeing it does
 * nothing and asking about it answers "no such block". Only the program's own import table in memory is changed. If the
 * list is ever wrong, a block is not freed.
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
static HGLOBAL (WINAPI *realHandle)(LPCVOID);
static SIZE_T (WINAPI *realSize)(HGLOBAL);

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

/* A movable block is named by a handle and its data sits elsewhere. Handles end in 4, data addresses in 0 or 8. */
static void *data_of(HGLOBAL block)
{
    void *data = NULL;
    if (((DWORD_PTR)block & 7) == 4 && (data = GlobalLock(block))) GlobalUnlock(block);
    return data;
}

static void given_out(HGLOBAL block)
{
    void *data = data_of(block);
    in_use(block); if (data) in_use(data);
}

static void taken_back(HGLOBAL block, void *data)
{
    not_in_use(block); if (data) not_in_use(data);
}

/* The lock is held across the real call, so no other thread can be given the address before it is noted. */
static HGLOBAL WINAPI guardedAlloc(UINT flags, SIZE_T size)
{
    EnterCriticalSection(&lock);
    HGLOBAL block = realAlloc(flags, size); DWORD error = GetLastError();
    if (block) given_out(block);
    LeaveCriticalSection(&lock); SetLastError(error);
    return block;
}

static HGLOBAL WINAPI guardedReAlloc(HGLOBAL old, SIZE_T size, UINT flags)
{
    EnterCriticalSection(&lock);
    void *data = data_of(old); HGLOBAL block = realReAlloc(old, size, flags); DWORD error = GetLastError();
    if (block) { taken_back(old, data); given_out(block); }
    LeaveCriticalSection(&lock); SetLastError(error);
    return block;
}

static HGLOBAL WINAPI guardedFree(HGLOBAL block)
{
    EnterCriticalSection(&lock);
    HGLOBAL left = NULL; DWORD error = GetLastError();
    if (block && !*find(block)) { void *data = data_of(block); left = realFree(block); error = GetLastError(); if (!left) taken_back(block, data); }
    LeaveCriticalSection(&lock); SetLastError(error);
    return left;
}

static HGLOBAL WINAPI guardedHandle(LPCVOID block)
{
    EnterCriticalSection(&lock);
    HGLOBAL handle = NULL; DWORD error = ERROR_INVALID_HANDLE;
    if (!*find((void *)block)) { handle = realHandle(block); error = GetLastError(); }
    LeaveCriticalSection(&lock); SetLastError(error);
    return handle;
}

static SIZE_T WINAPI guardedSize(HGLOBAL block)
{
    EnterCriticalSection(&lock);
    SIZE_T size = 0; DWORD error = ERROR_INVALID_HANDLE;
    if (!*find(block)) { size = realSize(block); error = GetLastError(); }
    LeaveCriticalSection(&lock); SetLastError(error);
    return size;
}

/* Where the running program keeps the address of one kernel32 function, or NULL if it does not import it. */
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
    void **a = slot("GlobalAlloc"), **r = slot("GlobalReAlloc"), **f = slot("GlobalFree"), **h = slot("GlobalHandle"), **s = slot("GlobalSize");
    if (!a || !f || !(nodes = HeapCreate(0, 0, 0))) return;       /* Nothing to guard. */
    InitializeCriticalSection(&lock);
    realAlloc = (HGLOBAL (WINAPI *)(UINT, SIZE_T))*a; realFree = (HGLOBAL (WINAPI *)(HGLOBAL))*f;
    if (r) realReAlloc = (HGLOBAL (WINAPI *)(HGLOBAL, SIZE_T, UINT))*r;
    if (h) realHandle = (HGLOBAL (WINAPI *)(LPCVOID))*h;
    if (s) realSize = (SIZE_T (WINAPI *)(HGLOBAL))*s;
    redirect(a, guardedAlloc); redirect(f, guardedFree);
    if (r) redirect(r, guardedReAlloc);
    if (h) redirect(h, guardedHandle);
    if (s) redirect(s, guardedSize);
}
