#define WIN32_LEAN_AND_MEAN
#include <windows.h>

#include <filesystem>
#include <fstream>
#include <iterator>
#include <string>

// This process stays alive after Unity exits. It cannot serialize Unity's
// in-memory scene; it only records an unclean exit for the next Editor launch.
int wmain(int argc, wchar_t* argv[])
{
    if (argc != 5) return 2;

    wchar_t* end = nullptr;
    const unsigned long parsedPid = wcstoul(argv[1], &end, 10);
    if (*end != L'\0' || parsedPid == 0) return 2;

    const std::wstring sessionId(argv[2]);
    const std::wstring mutexName = L"Local\\wmAutoSave_" + sessionId;
    HANDLE mutex = CreateMutexW(nullptr, FALSE, mutexName.c_str());
    if (mutex == nullptr) return 3;
    if (GetLastError() == ERROR_ALREADY_EXISTS)
    {
        CloseHandle(mutex);
        return 0;
    }

    HANDLE editor = OpenProcess(SYNCHRONIZE | PROCESS_QUERY_LIMITED_INFORMATION,
        FALSE, static_cast<DWORD>(parsedPid));
    if (editor == nullptr)
    {
        CloseHandle(mutex);
        return 4;
    }

    const DWORD waitResult = WaitForSingleObject(editor, INFINITE);
    DWORD exitCode = 0;
    if (waitResult == WAIT_OBJECT_0)
        GetExitCodeProcess(editor, &exitCode);
    CloseHandle(editor);

    if (waitResult != WAIT_OBJECT_0)
    {
        CloseHandle(mutex);
        return 5;
    }

    const std::filesystem::path markerPath(argv[3]);
    std::ifstream marker(markerPath, std::ios::binary);
    const std::string contents((std::istreambuf_iterator<char>(marker)),
        std::istreambuf_iterator<char>());
    std::string token;
    token.reserve(sessionId.size());
    for (const wchar_t character : sessionId)
    {
        if (character > 127)
        {
            CloseHandle(mutex);
            return 2;
        }
        token.push_back(static_cast<char>(character));
    }

    // A clean Unity quit removes the marker. Also reject a marker from a
    // different session if the project was reopened unusually quickly.
    if (contents.find(token) != std::string::npos)
    {
        const std::filesystem::path crashRecordPath(argv[4]);
        std::ofstream record(crashRecordPath, std::ios::binary | std::ios::trunc);
        if (record)
        {
            SYSTEMTIME utc;
            GetSystemTime(&utc);
            record << "sessionId=" << token << "\n"
                   << "processId=" << parsedPid << "\n"
                   << "exitCode=" << exitCode << "\n"
                   << "utc=" << utc.wYear << '-' << utc.wMonth << '-' << utc.wDay
                   << 'T' << utc.wHour << ':' << utc.wMinute << ':' << utc.wSecond
                   << "Z\n";
        }
    }

    CloseHandle(mutex);
    return 0;
}
