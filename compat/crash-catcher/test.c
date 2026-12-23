/* Checks crash_catcher.exe with a stand-in that ends normally, handles a fault itself, or crashes. No game needed. */
#include <windows.h>
#include <stdio.h>
#include <string.h>

static int checks, failed;
static void check(int ok, const char *what) { checks++; if (!ok) { failed++; printf("FAILED: %s\n", what); } }
static int handled; static volatile int zero;
static LONG CALLBACK skip(EXCEPTION_POINTERS *p) { if (p->ExceptionRecord->ExceptionCode != 0xE0000001) return EXCEPTION_CONTINUE_SEARCH; handled = 1; return EXCEPTION_CONTINUE_EXECUTION; }

static int stand_in(const char *how) {
    SetErrorMode(SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX);
    Sleep(700); /* time for the helper to attach */
    if (!strcmp(how, "handled")) { AddVectoredExceptionHandler(1, skip); RaiseException(0xE0000001, 0, 0, NULL); return handled ? 7 : 8; }
    if (!strcmp(how, "wild")) ((void (*)(void))(ULONG_PTR)(0x40 + zero))(); /* a jump to nowhere, as Classic did */
    if (!strcmp(how, "write")) *(volatile int *)(ULONG_PTR)(0x20 + zero) = 1;
    return 5;
}
static HANDLE run(char *line) { STARTUPINFOA s = { sizeof s }; PROCESS_INFORMATION p; if (!CreateProcessA(NULL, line, NULL, NULL, FALSE, CREATE_NO_WINDOW, NULL, NULL, &s, &p)) return NULL; CloseHandle(p.hThread); return p.hProcess; }
static DWORD ended(HANDLE h) { DWORD c = 999; if (!h) return c; if (WaitForSingleObject(h, 15000)) TerminateProcess(h, 998); GetExitCodeProcess(h, &c); CloseHandle(h); return c; }
static long size(const char *path) { WIN32_FILE_ATTRIBUTE_DATA d; return GetFileAttributesExA(path, GetFileExInfoStandard, &d) ? (long)d.nFileSizeLow : -1; }

int main(int argc, char **argv) {
    static const struct { const char *how, *dump; int helper; DWORD game; } cases[] = {
        { "normal", "test.dmp", 0, 5 }, { "handled", "test.dmp", 0, 7 }, { "write", "test.dmp", 3, 0xC0000005 }, { "wild", "test.dmp", 3, 0xC0000005 }, { "write", "no-such-folder\\test.dmp", 2, 0xC0000005 } };
    char self[MAX_PATH], line[2 * MAX_PATH], text[80]; int i;
    if (argc == 2) return stand_in(argv[1]);
    GetModuleFileNameA(NULL, self, MAX_PATH);
    for (i = 0; i < (int)(sizeof cases / sizeof *cases); i++) {
        HANDLE game, helper;
        DeleteFileA("test.dmp"); sprintf(line, "\"%s\" %s", self, cases[i].how); game = run(line);
        sprintf(line, "crash_catcher.exe %lu %s", GetProcessId(game), cases[i].dump); helper = run(line);
        sprintf(text, "%s: helper's answer", cases[i].how); check(ended(helper) == (DWORD)cases[i].helper, text);
        sprintf(text, "%s: program ended as it would alone", cases[i].how); check(ended(game) == cases[i].game, text);
        sprintf(text, "%s: dump only after a crash", cases[i].how); check((size("test.dmp") > 100000) == (cases[i].helper == 3), text);
    }
    DeleteFileA("test.dmp");
    strcpy(line, "crash_catcher.exe"); check(ended(run(line)) == 1, "no arguments");
    strcpy(line, "crash_catcher.exe 4 test.dmp"); check(ended(run(line)) == 1, "a process it may not watch");
    printf("crash-catcher: %d checks, %d failed\n", checks, failed); return failed != 0;
}
