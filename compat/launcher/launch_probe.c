#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <wchar.h>

int wmain(int argc, wchar_t **argv)
{
    if (argc == 2 && wcscmp(argv[1], L"wait") == 0) {
        Sleep(750);
        HANDLE marker = CreateFileW(L"successor-finished", GENERIC_WRITE, 0, NULL, CREATE_NEW, FILE_ATTRIBUTE_NORMAL, NULL);
        if (marker == INVALID_HANDLE_VALUE)
            return 4;
        CloseHandle(marker);
        return 0;
    }

    wchar_t folder[MAX_PATH], program[MAX_PATH];
    if (!GetCurrentDirectoryW(ARRAYSIZE(folder), folder) ||
        !GetModuleFileNameW(NULL, program, ARRAYSIZE(program)))
        return 2;
    wchar_t *separator = wcsrchr(program, L'\\');
    if (!separator)
        return 2;
    *separator = 0;
    if (_wcsicmp(folder, program) != 0)
        return 2;
    if (argc == 2 && wcscmp(argv[1], L"abnormal") == 0)
        return (int)0xc0000005;
    if (argc == 2 && wcscmp(argv[1], L"handoff") == 0) {
        wchar_t command[] = L"Launcher\\BShipL.exe wait";
        STARTUPINFOW startup = { .cb = sizeof(startup) };
        PROCESS_INFORMATION child;
        if (!CreateProcessW(NULL, command, NULL, NULL, FALSE, 0, NULL, NULL, &startup, &child))
            return 3;
        CloseHandle(child.hThread);
        CloseHandle(child.hProcess);
    }
    return 0;
}
