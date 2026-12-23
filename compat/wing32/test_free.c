/* Tests the double-free guard as the game meets it: test_free.exe <path to wing32.dll>. */
#include <windows.h>
#include <stdio.h>

static int failed, checks;
#define CHECK(x) do { checks++; if (!(x)) { failed++; printf("FAILED line %d: %s\n", __LINE__, #x); } } while (0)
#define SIZE 40000      /* Too large for the small-block pools, so that a freed address is reused at once. */

/* Free a block, let someone else get the same memory, then free the old address again as the game does.
   Returns 1 if the other owner kept its memory, 0 if it was taken away, -1 if the address was not reused. */
static int stale_free(void)
{
    HANDLE heap = GetProcessHeap(); void *other[64]; int n = 0, kept = -1;
    HGLOBAL old = GlobalAlloc(GMEM_FIXED, SIZE); GlobalFree(old);
    while (n < 64) { other[n] = HeapAlloc(heap, 0, SIZE); if (other[n++] == old) break; }
    if (other[n - 1] == old) {
        GlobalUnlock(GlobalHandle(old)); GlobalFree(GlobalHandle(old));
        void *next = HeapAlloc(heap, 0, SIZE); kept = next != old;     /* Given out twice means it was taken away. */
        HeapFree(heap, 0, next); if (!kept) n--;
    }
    while (n--) HeapFree(heap, 0, other[n]);
    return kept;
}

/* Ask about an old address after someone else has filled that memory. Returns 1 if their data is unchanged, 0 if Windows
   changed it, -1 if the memory was not reused. */
static int stale_question(BOOL size)
{
    HANDLE heap = GetProcessHeap(); void *held[64]; int n = 0, result = -1; HGLOBAL a = NULL, b = NULL;
    while (n < 60) {        /* two neighbours */
        a = GlobalAlloc(GMEM_FIXED, SIZE); b = GlobalAlloc(GMEM_FIXED, SIZE);
        if ((char *)b - (char *)a == SIZE + 8) break;
        held[n++] = a; held[n++] = b; a = b = NULL;
    }
    if (a) {
        GlobalFree(a); GlobalFree(b);
        void *spare[64]; int m = 0; DWORD *other = NULL;
        while (m < 64) { spare[m] = HeapAlloc(heap, 0, 2 * SIZE); if (spare[m++] == a) { other = a; break; } }
        if (other) {
            for (int i = 0; i < 2 * SIZE / 4; i++) other[i] = 0x04AE5790;
            if (size) GlobalSize(b); else GlobalHandle(b);
            result = 1; for (int i = 0; i < 2 * SIZE / 4; i++) if (other[i] != 0x04AE5790) result = 0;
        }
        while (m--) HeapFree(heap, 0, spare[m]);
    }
    while (n--) GlobalFree(held[n]);
    return result;
}

static DWORD WINAPI busy(void *seed)
{
    DWORD x = (DWORD)(DWORD_PTR)seed; DWORD bad = 0;
    for (int i = 0; i < 20000; i++) {
        x = x * 1103515245 + 12345; SIZE_T size = (x >> 8) % 3000 + 4; DWORD *p = GlobalAlloc(GMEM_FIXED, size);
        if (!p) { bad++; continue; }
        *p = x; if (i % 5 == 0) p = GlobalReAlloc(p, size + 500, GMEM_MOVEABLE);
        if (!p || *p != x) bad++;
        if (GlobalFree(p)) bad++;
    }
    return bad;
}

int main(int argc, char **argv)
{
    HGLOBAL elsewhere = LocalAlloc(LMEM_FIXED, 77777);
    /* Without the guard, Windows really does take the memory away and change the other owner's data. */
    CHECK(stale_free() == 0); CHECK(stale_question(FALSE) == 0); printf("GlobalSize on an old address, unguarded: %d\n", stale_question(TRUE));
    if (argc < 2 || !LoadLibraryA(argv[1])) { printf("cannot load the library: %lu\n", GetLastError()); return 1; }
    for (int i = 0; i < 20; i++) { CHECK(stale_free() == 1); CHECK(stale_question(FALSE) == 1); CHECK(stale_question(TRUE) == 1); }

    /* Ordinary use is unchanged. */
    HGLOBAL a = GlobalAlloc(GPTR, 100); CHECK(a && GlobalSize(a) == 100 && !*(char *)a);
    CHECK(GlobalHandle(a) == a);
    CHECK(GlobalFree(a) == NULL); CHECK(GlobalFree(a) == NULL); CHECK(GlobalFree(NULL) == NULL); CHECK(!GlobalHandle(a) && !GlobalSize(a));
    HGLOBAL m = GlobalAlloc(GMEM_MOVEABLE, 5000); char *p = GlobalLock(m); CHECK(p && GlobalHandle(p) == m); p[4999] = 7;
    CHECK(!GlobalUnlock(m)); m = GlobalReAlloc(m, 90000, GMEM_MOVEABLE); p = GlobalLock(m); CHECK(p && p[4999] == 7); GlobalUnlock(m);
    p = GlobalLock(m); GlobalUnlock(m); CHECK(GlobalFree(m) == NULL); CHECK(GlobalFree(m) == NULL); CHECK(!GlobalHandle(p));
    /* Movable and fixed blocks take turns at the same addresses. */
    for (int i = 0; i < 2000; i++) {
        HGLOBAL f = GlobalAlloc(GMEM_FIXED, 5000 + i % 7 * 900), h = GlobalAlloc(GHND, 5000 + i % 5 * 900); void *d = GlobalLock(h);
        if (GlobalHandle(f) != f || GlobalHandle(d) != h || GlobalSize(h) < 5000) { CHECK(!"mixed blocks"); break; }
        GlobalUnlock(h); if (i & 1) { GlobalFree(f); GlobalFree(h); } else { GlobalFree(h); GlobalFree(f); }
    }
    /* A block that is given out again can be freed again, so nothing leaks. */
    HeapSetInformation(GetProcessHeap(), HeapEnableTerminationOnCorruption, NULL, 0);
    MEMORYSTATUS before, after; GlobalMemoryStatus(&before);
    for (int i = 0; i < 20000; i++) GlobalFree(GlobalAlloc(GMEM_FIXED, 100000));
    GlobalMemoryStatus(&after); CHECK(before.dwAvailVirtual - after.dwAvailVirtual < 50000000);
    /* A block from another function is freed too, unless the program itself freed something at that address before. */
    GlobalFree(elsewhere); HGLOBAL again = LocalAlloc(LMEM_FIXED, 77777); CHECK(again == elsewhere); LocalFree(again);

    HANDLE t[8]; DWORD bad = 0, code;
    for (int i = 0; i < 8; i++) t[i] = CreateThread(NULL, 0, busy, (void *)(DWORD_PTR)(i + 1), 0, NULL);
    WaitForMultipleObjects(8, t, TRUE, INFINITE);
    for (int i = 0; i < 8; i++) { GetExitCodeThread(t[i], &code); bad += code; }
    CHECK(bad == 0); CHECK(HeapValidate(GetProcessHeap(), 0, NULL));
    printf("wing32 free guard: %d checks, %d failed\n", checks, failed);
    return failed != 0;
}
