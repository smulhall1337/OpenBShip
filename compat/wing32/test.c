/* Tests wing32.dll without the game: test.exe <path to wing32.dll>. */
#include <windows.h>
#include <stdio.h>

static int failed, checks;
#define CHECK(x) do { checks++; if (!(x)) { failed++; printf("FAILED line %d: %s\n", __LINE__, #x); } } while (0)

int main(int argc, char **argv)
{
    HMODULE dll = argc > 1 ? LoadLibraryA(argv[1]) : NULL;
    if (!dll) { printf("cannot load the library: %lu\n", GetLastError()); return 1; }
#define GET(type, name, args) type (WINAPI *name) args = (type (WINAPI *) args)(void *)GetProcAddress(dll, #name); if (!name) { printf("missing export %s\n", #name); return 1; }
    GET(HDC, WinGCreateDC, (void))
    GET(BOOL, WinGRecommendDIBFormat, (BITMAPINFO *))
    GET(HBITMAP, WinGCreateBitmap, (HDC, const BITMAPINFO *, void **))
    GET(void *, WinGGetDIBPointer, (HBITMAP, BITMAPINFO *))
    GET(UINT, WinGGetDIBColorTable, (HDC, UINT, UINT, RGBQUAD *))
    GET(UINT, WinGSetDIBColorTable, (HDC, UINT, UINT, const RGBQUAD *))
    GET(BOOL, WinGBitBlt, (HDC, int, int, int, int, HDC, int, int))
    GET(BOOL, WinGStretchBlt, (HDC, int, int, int, int, HDC, int, int, int, int))
    GET(HPALETTE, WinGCreateHalftonePalette, (void))
    GET(HBRUSH, WinGCreateHalftoneBrush, (HDC, COLORREF, int))
    /* Programs may also import by number. */
    CHECK((void *)GetProcAddress(dll, (LPCSTR)3) == (void *)WinGCreateDC);
    CHECK((void *)GetProcAddress(dll, (LPCSTR)9) == (void *)WinGSetDIBColorTable);

    struct { BITMAPINFOHEADER h; RGBQUAD c[256]; } info = {0};
    CHECK(WinGRecommendDIBFormat((BITMAPINFO *)&info));
    CHECK(info.h.biSize == 40 && info.h.biPlanes == 1 && info.h.biBitCount == 8 && info.h.biCompression == BI_RGB);
    int up = info.h.biHeight;
    CHECK(up == 1 || up == -1);

    /* As the game does it: recommended format, its own size, then draw through the pointer. */
    info.h.biWidth = 640; info.h.biHeight = 480 * up;
    HDC dc = WinGCreateDC(); BYTE *bits = NULL;
    HBITMAP bitmap = WinGCreateBitmap(dc, (BITMAPINFO *)&info, (void **)&bits);
    CHECK(dc && bitmap && bits);
    HGDIOBJ old = SelectObject(dc, bitmap);
    RGBQUAD set[3] = {{10, 20, 30, 0}, {200, 100, 50, 0}, {1, 2, 3, 0}}, got[3] = {{0}};
    CHECK(WinGSetDIBColorTable(dc, 5, 3, set) == 3);
    CHECK(WinGGetDIBColorTable(dc, 5, 3, got) == 3 && !memcmp(set, got, sizeof set));
    memset(bits, 5, 640 * 480);
    int row = up < 0 ? 2 : 477;            /* the third line from the top */
    bits[row * 640 + 7] = 6;
    CHECK(GetPixel(dc, 0, 0) == RGB(30, 20, 10));
    CHECK(GetPixel(dc, 7, 2) == RGB(50, 100, 200));

    BITMAPINFO seen = {0};
    CHECK(WinGGetDIBPointer(bitmap, &seen) == bits && seen.bmiHeader.biWidth == 640 && seen.bmiHeader.biBitCount == 8);
    CHECK(WinGGetDIBPointer(bitmap, NULL) == bits);

    BITMAPINFO big = {{40, 64, -64, 1, 32, BI_RGB, 0, 0, 0, 0, 0}, {{0}}}; DWORD *screen = NULL;
    HDC to = CreateCompatibleDC(NULL); HBITMAP target = CreateDIBSection(to, &big, DIB_RGB_COLORS, (void **)&screen, NULL, 0);
    SelectObject(to, target);
    CHECK(WinGBitBlt(to, 10, 10, 8, 8, dc, 4, 0)); GdiFlush();
    CHECK((screen[12 * 64 + 13] & 0xffffff) == 0x3264c8);
    CHECK((screen[10 * 64 + 10] & 0xffffff) == 0x1e140a);
    CHECK(screen[9 * 64 + 10] == 0 && screen[18 * 64 + 10] == 0);      /* nothing outside the rectangle */
    SetStretchBltMode(to, HALFTONE);
    CHECK(WinGStretchBlt(to, 20, 20, 16, 16, dc, 4, 0, 8, 8)); GdiFlush();
    CHECK((screen[24 * 64 + 26] & 0xffffff) == 0x3264c8 && (screen[25 * 64 + 27] & 0xffffff) == 0x3264c8);
    CHECK(GetStretchBltMode(to) == HALFTONE);                          /* the caller's mode is put back */

    HPALETTE palette = WinGCreateHalftonePalette(); HBRUSH brush = WinGCreateHalftoneBrush(to, RGB(9, 8, 7), 0); LOGBRUSH look = {0};
    CHECK(palette && GetPaletteEntries(palette, 0, 0, NULL) == 256);
    CHECK(brush && GetObjectA(brush, sizeof look, &look) && look.lbColor == RGB(9, 8, 7));

    /* Wrong use must fail, not crash. */
    CHECK(!WinGRecommendDIBFormat(NULL));
    CHECK(!WinGCreateBitmap(dc, NULL, NULL));
    info.h.biBitCount = 77; CHECK(!WinGCreateBitmap(dc, (BITMAPINFO *)&info, NULL)); info.h.biBitCount = 8;
    CHECK(!WinGGetDIBPointer(NULL, NULL));
    CHECK(!WinGGetDIBPointer((HBITMAP)GetStockObject(BLACK_BRUSH), &seen));
    CHECK(!WinGBitBlt(to, 0, 0, 1, 1, NULL, 0, 0));
    CHECK(WinGSetDIBColorTable(NULL, 0, 1, set) == 0);

    /* The game creates and deletes these as it changes screens: no handles may be lost. */
    DeleteObject(palette); DeleteObject(brush);
    DWORD before = GetGuiResources(GetCurrentProcess(), GR_GDIOBJECTS);
    for (int i = 0; i < 500; i++) {
        HDC d = WinGCreateDC(); HBITMAP b = WinGCreateBitmap(d, (BITMAPINFO *)&info, NULL); HGDIOBJ o = SelectObject(d, b);
        SelectObject(d, o); DeleteObject(b); DeleteDC(d);
    }
    CHECK(GetGuiResources(GetCurrentProcess(), GR_GDIOBJECTS) == before);
    SelectObject(dc, old); DeleteObject(bitmap); DeleteDC(dc);
    printf("wing32: %d checks, %d failed\n", checks, failed);
    return failed != 0;
}
