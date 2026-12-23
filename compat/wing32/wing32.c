/* A small wing32.dll for current Windows, placed beside a game that needs WinG.
 *
 * WinG was Microsoft's 1994 library for fast 8-bit bitmaps. Windows no longer has it, and Microsoft's own copy
 * refuses to load from anywhere but System32. Each WinG function has a direct equivalent in today's GDI, so this
 * file only passes the calls on. Written from the documented behaviour of the API; contains no Microsoft code.
 */
#include <windows.h>

/* Plain export names: the game asks for "WinGCreateDC", not "_WinGCreateDC@0". */
#define WING(type, name, args) type WINAPI name args __asm__("_" #name); type WINAPI name args

WING(HDC, WinGCreateDC, (void)) { return CreateCompatibleDC(NULL); }

/* 8 bits, uncompressed. A height of -1 tells the caller that top-down bitmaps are the preferred kind. */
WING(BOOL, WinGRecommendDIBFormat, (BITMAPINFO *format))
{
    if (!format) return FALSE;
    ZeroMemory(&format->bmiHeader, sizeof format->bmiHeader);
    format->bmiHeader.biSize = sizeof format->bmiHeader;
    format->bmiHeader.biWidth = 320;
    format->bmiHeader.biHeight = -1;
    format->bmiHeader.biPlanes = 1;
    format->bmiHeader.biBitCount = 8;
    format->bmiHeader.biCompression = BI_RGB;
    return TRUE;
}

WING(HBITMAP, WinGCreateBitmap, (HDC dc, const BITMAPINFO *format, void **bits))
{
    void *unused;
    if (!format) return NULL;
    return CreateDIBSection(dc, format, DIB_RGB_COLORS, bits ? bits : &unused, NULL, 0);
}

WING(void *, WinGGetDIBPointer, (HBITMAP bitmap, BITMAPINFO *format))
{
    DIBSECTION section;
    if (GetObjectA(bitmap, sizeof section, &section) != sizeof section) return NULL;
    if (format) format->bmiHeader = section.dsBmih;
    return section.dsBm.bmBits;
}

WING(UINT, WinGGetDIBColorTable, (HDC dc, UINT start, UINT count, RGBQUAD *colors)) { return GetDIBColorTable(dc, start, count, colors); }
WING(UINT, WinGSetDIBColorTable, (HDC dc, UINT start, UINT count, const RGBQUAD *colors)) { return SetDIBColorTable(dc, start, count, colors); }

WING(BOOL, WinGBitBlt, (HDC to, int x, int y, int width, int height, HDC from, int fromX, int fromY))
{
    return BitBlt(to, x, y, width, height, from, fromX, fromY, SRCCOPY);
}

WING(BOOL, WinGStretchBlt, (HDC to, int x, int y, int width, int height, HDC from, int fromX, int fromY, int fromWidth, int fromHeight))
{
    int before = SetStretchBltMode(to, COLORONCOLOR);
    BOOL done = StretchBlt(to, x, y, width, height, from, fromX, fromY, fromWidth, fromHeight, SRCCOPY);
    if (before) SetStretchBltMode(to, before);
    return done;
}

WING(HPALETTE, WinGCreateHalftonePalette, (void)) { return CreateHalftonePalette(NULL); }

/* Screens now show the exact colour, so the dither pattern the caller asked for is not needed. */
WING(HBRUSH, WinGCreateHalftoneBrush, (HDC dc, COLORREF color, int dither)) { (void)dc; (void)dither; return CreateSolidBrush(color); }

void free_guard_start(void);     /* free_guard.c */

BOOL WINAPI DllMain(HINSTANCE self, DWORD reason, void *reserved)
{
    (void)reserved;
    if (reason == DLL_PROCESS_ATTACH) { DisableThreadLibraryCalls(self); free_guard_start(); }
    return TRUE;
}
