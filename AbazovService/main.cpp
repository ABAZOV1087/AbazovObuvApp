#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <tlhelp32.h>
#include <stdio.h>
#include <wchar.h>

#pragma comment(lib, "advapi32.lib")

#define SERVICE_NAME "AbazovService"
#define LOG_DIR_PATH "C:\\Temp"
#define LOG_FILE_PATH "C:\\Temp\\ServiceFile.log"
#define MONITOR_EXE_NAME L"notepad.exe"
#define MONITOR_EXE_PATH L"C:\\Windows\\System32\\notepad.exe"
#define CHECK_INTERVAL_MS 3000

static SERVICE_STATUS gServiceStatus;
static SERVICE_STATUS_HANDLE gStatusHandle = NULL;
static HANDLE gStopEvent = NULL;

static void AppendLogLine(const char* text)
{
    CreateDirectoryA(LOG_DIR_PATH, NULL);
    FILE* file = fopen(LOG_FILE_PATH, "a");
    if (file == NULL)
    {
        return;
    }
    fprintf(file, "%s\n", text);
    fclose(file);
}

static void UpdateServiceState(DWORD state, DWORD controls, DWORD win32ExitCode, DWORD checkPoint)
{
    gServiceStatus.dwServiceType = SERVICE_WIN32_OWN_PROCESS;
    gServiceStatus.dwCurrentState = state;
    gServiceStatus.dwControlsAccepted = controls;
    gServiceStatus.dwWin32ExitCode = win32ExitCode;
    gServiceStatus.dwServiceSpecificExitCode = 0;
    gServiceStatus.dwCheckPoint = checkPoint;
    gServiceStatus.dwWaitHint = 0;
    SetServiceStatus(gStatusHandle, &gServiceStatus);
}

static int CheckProcessActive(const wchar_t* exeName)
{
    int found = 0;
    HANDLE snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snapshot == INVALID_HANDLE_VALUE)
    {
        return 0;
    }
    PROCESSENTRY32W entry;
    ZeroMemory(&entry, sizeof(entry));
    entry.dwSize = sizeof(entry);
    if (Process32FirstW(snapshot, &entry))
    {
        do
        {
            if (_wcsicmp(entry.szExeFile, exeName) == 0)
            {
                found = 1;
                break;
            }
        } while (Process32NextW(snapshot, &entry));
    }
    CloseHandle(snapshot);
    return found;
}

static int LaunchMonitoredApp(const wchar_t* fullPath)
{
    STARTUPINFOW startupInfo;
    PROCESS_INFORMATION processInfo;
    wchar_t cmdLine[MAX_PATH];
    ZeroMemory(&startupInfo, sizeof(startupInfo));
    ZeroMemory(&processInfo, sizeof(processInfo));
    startupInfo.cb = sizeof(startupInfo);
    wcsncpy(cmdLine, fullPath, MAX_PATH - 1);
    cmdLine[MAX_PATH - 1] = L'\0';
    if (CreateProcessW(NULL, cmdLine, NULL, NULL, FALSE, 0, NULL, NULL, &startupInfo, &processInfo))
    {
        CloseHandle(processInfo.hThread);
        CloseHandle(processInfo.hProcess);
        return 1;
    }
    return 0;
}

VOID WINAPI ServiceCtrlHandler(DWORD controlCode)
{
    if (controlCode == SERVICE_CONTROL_STOP || controlCode == SERVICE_CONTROL_SHUTDOWN)
    {
        if (gServiceStatus.dwCurrentState != SERVICE_RUNNING)
        {
            return;
        }
        UpdateServiceState(SERVICE_STOP_PENDING, 0, 0, 1);
        if (gStopEvent != NULL)
        {
            SetEvent(gStopEvent);
        }
    }
}

VOID WINAPI ServiceMain(DWORD argc, LPSTR* argv)
{
    int nCount = 0;
    char messageBuffer[160];
    (void)argc;
    (void)argv;

    gStatusHandle = RegisterServiceCtrlHandlerA(SERVICE_NAME, ServiceCtrlHandler);
    if (gStatusHandle == NULL)
    {
        return;
    }

    UpdateServiceState(SERVICE_START_PENDING, 0, 0, 0);
    gStopEvent = CreateEventA(NULL, TRUE, FALSE, NULL);
    if (gStopEvent == NULL)
    {
        UpdateServiceState(SERVICE_STOPPED, 0, GetLastError(), 1);
        return;
    }

    UpdateServiceState(SERVICE_RUNNING, SERVICE_ACCEPT_STOP | SERVICE_ACCEPT_SHUTDOWN, 0, 0);
    AppendLogLine("Service AbazovService started");

    while (WaitForSingleObject(gStopEvent, CHECK_INTERVAL_MS) == WAIT_TIMEOUT)
    {
        nCount++;
        sprintf(messageBuffer, "Iteration nCount = %d", nCount);
        AppendLogLine(messageBuffer);
        if (CheckProcessActive(MONITOR_EXE_NAME))
        {
            AppendLogLine("Monitoring: application is running");
        }
        else
        {
            AppendLogLine("Monitoring: application is not running");
            if (LaunchMonitoredApp(MONITOR_EXE_PATH))
            {
                AppendLogLine("Monitoring: application restarted");
            }
            else
            {
                sprintf(messageBuffer, "Monitoring: restart failed (error %lu)", GetLastError());
                AppendLogLine(messageBuffer);
            }
        }
    }

    AppendLogLine("Service AbazovService stopped");
    CloseHandle(gStopEvent);
    gStopEvent = NULL;
    UpdateServiceState(SERVICE_STOPPED, 0, 0, 2);
}

int main(void)
{
    char serviceName[] = SERVICE_NAME;
    char errorBuffer[160];
    SERVICE_TABLE_ENTRYA dispatchTable[] =
    {
        { serviceName, (LPSERVICE_MAIN_FUNCTIONA)ServiceMain },
        { NULL, NULL }
    };

    if (!StartServiceCtrlDispatcherA(dispatchTable))
    {
        DWORD errorCode = GetLastError();
        sprintf(errorBuffer, "StartServiceCtrlDispatcher failed (code %lu)", errorCode);
        AppendLogLine(errorBuffer);
        return (int)errorCode;
    }

    return 0;
}