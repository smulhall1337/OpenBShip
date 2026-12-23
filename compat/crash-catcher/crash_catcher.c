/* Watches one 32-bit program and saves a crash dump if it fails: crash_catcher <process id> <file.dmp>
   Windows does not always keep a dump for these games. Attach early; the program is not changed.
   Exit codes: 0 the program ended by itself, 3 it crashed and the dump was saved, 1 wrong use or no access, 2 dump not saved. */
#include <windows.h>
#include <dbghelp.h>
#include <stdio.h>
#include <stdlib.h>

static BOOL save(HANDLE process, DWORD pid, HANDLE thread, DWORD tid, EXCEPTION_RECORD *record, const char *path) {
    CONTEXT context; EXCEPTION_POINTERS pointers = { record, &context }; MINIDUMP_EXCEPTION_INFORMATION info = { tid, &pointers, FALSE };
    HANDLE file; BOOL ok;
    memset(&context, 0, sizeof context); context.ContextFlags = CONTEXT_FULL | CONTEXT_DEBUG_REGISTERS;
    if (!GetThreadContext(thread, &context)) return FALSE;
    file = CreateFileA(path, GENERIC_WRITE, 0, NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, NULL);
    if (file == INVALID_HANDLE_VALUE) return FALSE;
    ok = MiniDumpWriteDump(process, pid, file, MiniDumpWithFullMemory | MiniDumpWithUnloadedModules, &info, NULL, NULL);
    CloseHandle(file);
    if (!ok) DeleteFileA(path);
    return ok;
}

int main(int argc, char **argv) {
    DWORD pid = argc == 3 ? strtoul(argv[1], NULL, 10) : 0; HANDLE process = NULL; int result = 0;
    if (!pid) { fprintf(stderr, "Use: crash_catcher <process id> <file.dmp>\n"); return 1; }
    if (!DebugActiveProcess(pid)) { fprintf(stderr, "Cannot watch process %lu (error %lu)\n", pid, GetLastError()); return 1; }
    DebugSetProcessKillOnExit(FALSE); /* if this helper stops, the game goes on */
    puts("watching"); fflush(stdout);
    for (;;) {
        DEBUG_EVENT e; DWORD answer = DBG_CONTINUE;
        if (!WaitForDebugEvent(&e, INFINITE)) return 1;
        if (e.dwDebugEventCode == CREATE_PROCESS_DEBUG_EVENT) { process = e.u.CreateProcessInfo.hProcess; if (e.u.CreateProcessInfo.hFile) CloseHandle(e.u.CreateProcessInfo.hFile); }
        else if (e.dwDebugEventCode == LOAD_DLL_DEBUG_EVENT) { if (e.u.LoadDll.hFile) CloseHandle(e.u.LoadDll.hFile); }
        else if (e.dwDebugEventCode == EXCEPTION_DEBUG_EVENT) {
            EXCEPTION_RECORD *r = &e.u.Exception.ExceptionRecord;
            if (r->ExceptionCode != EXCEPTION_BREAKPOINT && r->ExceptionCode != 0x4000001F) answer = DBG_EXCEPTION_NOT_HANDLED;
            if (!e.u.Exception.dwFirstChance && result == 0) { /* the program did not deal with it itself */
                HANDLE thread = OpenThread(THREAD_GET_CONTEXT | THREAD_SUSPEND_RESUME | THREAD_QUERY_INFORMATION, FALSE, e.dwThreadId);
                result = thread && save(process, pid, thread, e.dwThreadId, r, argv[2]) ? 3 : 2;
                printf("crash %08lX at %08lX, dump %s\n", r->ExceptionCode, (DWORD)(ULONG_PTR)r->ExceptionAddress, result == 3 ? "saved" : "NOT saved"); fflush(stdout);
                if (thread) CloseHandle(thread);
            }
        }
        else if (e.dwDebugEventCode == EXIT_PROCESS_DEBUG_EVENT) { ContinueDebugEvent(e.dwProcessId, e.dwThreadId, DBG_CONTINUE); return result; }
        ContinueDebugEvent(e.dwProcessId, e.dwThreadId, answer);
    }
}
