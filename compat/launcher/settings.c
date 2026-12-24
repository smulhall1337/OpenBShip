#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <stdio.h>
#include <string.h>
#include <wchar.h>

// Build as a 32-bit console application without an application manifest.
static const wchar_t *const names[] = {
    L"BSDIR", L"GRAPATH", L"HWEBPATH", L"LWEBPATH", L"PALFILE", L"PINPPATH", L"SFXPATH"
};
#define VALUE_COUNT (sizeof(names) / sizeof(names[0]))
static const wchar_t virtual_prefix[] =
    L"Software\\Classes\\VirtualStore\\MACHINE\\SOFTWARE\\WOW6432Node\\";

typedef struct {
    DWORD type;
    DWORD size;
    BYTE *data;
    BOOL present;
    BOOL written;
} SavedValue;

static BOOL drive_path(const wchar_t *path)
{
    return ((path[0] >= L'A' && path[0] <= L'Z') || (path[0] >= L'a' && path[0] <= L'z')) &&
           path[1] == L':' && path[2] == L'\\';
}

static LSTATUS open_unredirected_check(wchar_t *key)
{
    // The write can be virtualized only when the machine key denies this user
    // write access. Check that with virtualization temporarily disabled.
    HKEY handle;
    LSTATUS result = RegOpenKeyExW(HKEY_LOCAL_MACHINE, key, 0, KEY_SET_VALUE, &handle);
    if (result == ERROR_SUCCESS) {
        RegCloseKey(handle);
        return ERROR_WRITE_PROTECT;
    }
    if (result != ERROR_FILE_NOT_FOUND && result != ERROR_PATH_NOT_FOUND)
        return result == ERROR_ACCESS_DENIED ? ERROR_SUCCESS : result;

    wchar_t *separator = wcsrchr(key, L'\\');
    while (separator) {
        *separator = 0;
        result = RegOpenKeyExW(HKEY_LOCAL_MACHINE, key, 0, KEY_CREATE_SUB_KEY, &handle);
        if (result != ERROR_FILE_NOT_FOUND && result != ERROR_PATH_NOT_FOUND)
            break;
        separator = wcsrchr(key, L'\\');
    }
    if (result == ERROR_SUCCESS) {
        RegCloseKey(handle);
        return ERROR_WRITE_PROTECT;
    }
    return result == ERROR_ACCESS_DENIED ? ERROR_SUCCESS : result;
}

static LSTATUS check_virtualization(const wchar_t *key)
{
    HANDLE token;
    if (!OpenProcessToken(GetCurrentProcess(), TOKEN_QUERY | TOKEN_ADJUST_DEFAULT, &token))
        return GetLastError();
    DWORD enabled, returned;
    LSTATUS result;
    if (!GetTokenInformation(token, TokenVirtualizationEnabled, &enabled, sizeof(enabled), &returned)) {
        result = GetLastError();
    } else if (!enabled) {
        result = ERROR_NOT_SUPPORTED;
    } else {
        DWORD disabled = 0;
        if (!SetTokenInformation(token, TokenVirtualizationEnabled, &disabled, sizeof(disabled))) {
            result = GetLastError();
        } else {
            wchar_t probe[128];
            wcscpy(probe, key);
            result = open_unredirected_check(probe);
            if (!SetTokenInformation(token, TokenVirtualizationEnabled, &enabled, sizeof(enabled)))
                result = GetLastError();
        }
    }
    CloseHandle(token);
    return result;
}

static LSTATUS save_value(HKEY key, const wchar_t *name, SavedValue *saved)
{
    LSTATUS result = RegQueryValueExW(key, name, NULL, &saved->type, NULL, &saved->size);
    if (result == ERROR_FILE_NOT_FOUND)
        return ERROR_SUCCESS;
    if (result != ERROR_SUCCESS)
        return result;
    saved->data = HeapAlloc(GetProcessHeap(), 0, saved->size ? saved->size : 1);
    if (!saved->data)
        return ERROR_OUTOFMEMORY;
    result = RegQueryValueExW(key, name, NULL, &saved->type, saved->data, &saved->size);
    saved->present = result == ERROR_SUCCESS;
    return result;
}

static LSTATUS check_value(HKEY key, const wchar_t *name, const wchar_t *value)
{
    wchar_t data[MAX_PATH];
    DWORD size = sizeof(data);
    DWORD type;
    LSTATUS result = RegQueryValueExW(key, name, NULL, &type, (BYTE *)data, &size);
    if (result != ERROR_SUCCESS)
        return result;
    size_t expected = (wcslen(value) + 1) * sizeof(wchar_t);
    return type == REG_SZ && size == expected && memcmp(data, value, expected) == 0
        ? ERROR_SUCCESS : ERROR_INVALID_DATA;
}

static int configure(const wchar_t *key, const wchar_t *const values[])
{
    LSTATUS result = check_virtualization(key);
    if (result != ERROR_SUCCESS) {
        fwprintf(stderr, L"Windows registry virtualization is unavailable or the machine key is writable (%ld). Run in a standard desktop session.\n", result);
        return 1;
    }

    wchar_t virtual_key[256];
    swprintf(virtual_key, ARRAYSIZE(virtual_key), L"%ls%ls", virtual_prefix, key + wcslen(L"Software\\"));
    SavedValue saved[VALUE_COUNT] = {0};
    HKEY per_user = NULL, legacy = NULL;
    BOOL new_key = FALSE;
    result = RegOpenKeyExW(HKEY_CURRENT_USER, virtual_key, 0, KEY_QUERY_VALUE | KEY_SET_VALUE, &per_user);
    if (result == ERROR_FILE_NOT_FOUND || result == ERROR_PATH_NOT_FOUND) {
        new_key = TRUE;
        result = ERROR_SUCCESS;
    }
    for (size_t i = 0; per_user && i < VALUE_COUNT && result == ERROR_SUCCESS; i++)
        result = save_value(per_user, names[i], &saved[i]);

    const wchar_t *step = L"save the previous per-user values";
    if (result == ERROR_SUCCESS) {
        step = L"open the legacy registry key";
        result = RegOpenKeyExW(HKEY_LOCAL_MACHINE, key, 0, KEY_QUERY_VALUE | KEY_SET_VALUE, &legacy);
        if (result == ERROR_FILE_NOT_FOUND || result == ERROR_PATH_NOT_FOUND)
            result = RegCreateKeyExW(HKEY_LOCAL_MACHINE, key, 0, NULL, 0,
                                     KEY_QUERY_VALUE | KEY_SET_VALUE, NULL, &legacy, NULL);
    }
    for (size_t i = 0; i < VALUE_COUNT && result == ERROR_SUCCESS; i++) {
        step = names[i];
        result = RegSetValueExW(legacy, names[i], 0, REG_SZ, (const BYTE *)values[i],
                                (DWORD)((wcslen(values[i]) + 1) * sizeof(wchar_t)));
        saved[i].written = result == ERROR_SUCCESS;
        if (result == ERROR_SUCCESS && !per_user)
            result = RegOpenKeyExW(HKEY_CURRENT_USER, virtual_key, 0,
                                   KEY_QUERY_VALUE | KEY_SET_VALUE, &per_user);
        if (result == ERROR_SUCCESS)
            result = check_value(per_user, names[i], values[i]);
        if (result == ERROR_SUCCESS)
            result = check_value(legacy, names[i], values[i]);
    }
    BOOL configured = result == ERROR_SUCCESS;
    if (configured) {
        puts("READY");
        fflush(stdout);
        // A newline, or a closed input pipe if the launcher exits, ends the lease.
        (void)getchar();
    } else {
        fwprintf(stderr, L"Could not apply or verify settings at %ls (Windows error %ld).\n", step, result);
    }

    BOOL restored = TRUE;
    for (size_t i = 0; i < VALUE_COUNT; i++) {
        if (saved[i].written) {
            result = per_user ? check_value(per_user, names[i], values[i]) : ERROR_INVALID_HANDLE;
            // Do not remove another writer's value if it changed during play.
            if (result == ERROR_SUCCESS) {
                result = saved[i].present
                    ? RegSetValueExW(per_user, names[i], 0, saved[i].type, saved[i].data, saved[i].size)
                    : RegDeleteValueW(per_user, names[i]);
            }
            if (result != ERROR_SUCCESS) {
                fwprintf(stderr, L"Could not restore %ls (Windows error %ld).\n", names[i], result);
                restored = FALSE;
            }
        }
        if (saved[i].data)
            HeapFree(GetProcessHeap(), 0, saved[i].data);
    }
    if (legacy)
        RegCloseKey(legacy);
    if (per_user) {
        DWORD subkeys = 0, count = 0;
        BOOL empty = new_key && RegQueryInfoKeyW(per_user, NULL, NULL, NULL, &subkeys,
                                                NULL, NULL, &count, NULL, NULL, NULL, NULL) == ERROR_SUCCESS &&
                     subkeys == 0 && count == 0;
        RegCloseKey(per_user);
        if (empty) {
            result = RegDeleteKeyW(HKEY_CURRENT_USER, virtual_key);
            if (result != ERROR_SUCCESS && result != ERROR_FILE_NOT_FOUND) {
                fwprintf(stderr, L"Could not remove the empty per-user key (Windows error %ld).\n", result);
                restored = FALSE;
            }
        }
    }
    return configured && restored ? 0 : 1;
}

int wmain(int argc, wchar_t **argv)
{
    if (argc != 3 || !drive_path(argv[1]) || !drive_path(argv[2]) || argv[2][3] != 0) {
        fputws(L"Usage: openbship-settings.exe <absolute game folder> <disc drive root>\n", stderr);
        return 2;
    }
#ifdef OPENBSHIP_SETTINGS_TEST
    wchar_t key[128];
    wchar_t fixture[33];
    DWORD length = GetEnvironmentVariableW(L"OPENBSHIP_SETTINGS_FIXTURE", fixture, ARRAYSIZE(fixture));
    if (!length) {
        swprintf(key, ARRAYSIZE(key), L"Software\\OpenBShipSettingsTest-%lu", GetCurrentProcessId());
    } else {
        if (length >= ARRAYSIZE(fixture) || wcsspn(fixture, L"0123456789abcdef") != length)
            return 2;
        swprintf(key, ARRAYSIZE(key), L"Software\\OpenBShipSettingsTest-%ls", fixture);
    }
#else
    const wchar_t *key = L"Software\\Hasbro_Interactive\\Battleship";
#endif
    wchar_t graphics[] = L"X:\\GRAPHICS";
    wchar_t high_movies[] = L"X:\\HWEBS";
    wchar_t low_movies[] = L"X:\\LWEBS";
    wchar_t picture_in_picture[] = L"X:\\PINP";
    wchar_t sound_effects[] = L"X:\\SFX";
    wchar_t *disc_paths[] = { graphics, high_movies, low_movies, picture_in_picture, sound_effects };
    for (size_t i = 0; i < ARRAYSIZE(disc_paths); i++)
        disc_paths[i][0] = argv[2][0];
    wchar_t palette[] = L"X:.\\Bship.pal";
    palette[0] = argv[1][0];
    const wchar_t *values[] = { L".", graphics, high_movies, low_movies, palette, picture_in_picture, sound_effects };
    return configure(key, values);
}
