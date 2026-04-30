#include "pch.h"

DWORD GetDotNetFReleaseVersion()
{
    HKEY hKey = nullptr;
    DWORD dwRelease = 0;
    DWORD dwSize = sizeof(DWORD);
    DWORD dwType = 0;
    BOOL bIsWow64 = FALSE;
    LPCTSTR pszSubKey = nullptr;

    IsWow64Process(GetCurrentProcess(), &bIsWow64);

    if (bIsWow64)
    {
        pszSubKey = TEXT("SOFTWARE\\Wow6432Node\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full");
    }
    else
    {
        pszSubKey = TEXT("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full");
    }

    // 打开注册表键
    LONG lResult = RegOpenKeyEx(HKEY_LOCAL_MACHINE,
        pszSubKey,
        0,
        KEY_READ,
        &hKey);
    if (lResult != ERROR_SUCCESS)
    {
        return 0;
    }

    // 查询 Release 值
    lResult = RegQueryValueEx(hKey,
        TEXT("Release"),
        nullptr,
        &dwType,
        reinterpret_cast<LPBYTE>(&dwRelease),
        &dwSize);
    if (lResult != ERROR_SUCCESS)
    {
        RegCloseKey(hKey);
        return 0;
    }

    // 确保类型为 REG_DWORD
    if (dwType != REG_DWORD)
    {
        RegCloseKey(hKey);
        return 0;
    }

    RegCloseKey(hKey);
    return dwRelease;
}


int WINAPI _tWinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance, LPTSTR lpCmdLine, int nCmdShow)
{
    if (GetDotNetFReleaseVersion() < 394802)
    {
        if (MessageBox(NULL, TEXT("是否是第一次在本机运行此软件？\r\n当前自动检测到系统缺少软件框架，\r\n这可能是由于有关功能未在本机安装。\r\n\r\n按下“是”以自动补齐框架。（需要一段时间）"), TEXT("询问"), MB_ICONINFORMATION | MB_YESNO) == IDYES)
        {
            STARTUPINFO si;
            PROCESS_INFORMATION pi;

            ZeroMemory(&si, sizeof(si));
            si.cb = sizeof(si);
            ZeroMemory(&pi, sizeof(pi));
            TCHAR cmdLine[] = TEXT("/norestart /passive /showrmui /ChainingPackage SFCLauncher");
            if (!CreateProcess(TEXT(".\\bin\\NDP462-KB3151800-x86-x64-AllOS-ENU.exe"), cmdLine, NULL, NULL, FALSE, 0, NULL, NULL, &si, &pi))
            {
                MessageBox(NULL, TEXT("无法自动安装 .NET Framework 4.6.2 。\r\n请手动安装并重试。"), TEXT("错误"), MB_ICONERROR | MB_OK);
                return 0;
            }

            WaitForSingleObject(pi.hProcess, INFINITE);
			DWORD dwExitCode;
			GetExitCodeProcess(pi.hProcess, &dwExitCode);
            CloseHandle(pi.hProcess);
            CloseHandle(pi.hThread);
            switch (dwExitCode)
            {
                case 1641:case 3010:
                    MessageBox(NULL, TEXT("安装成功。\r\n请重启计算机后重新运行此软件。"), TEXT("成功"), MB_ICONINFORMATION | MB_OK);return 0;
                case 1602:
					MessageBox(NULL, TEXT("已取消安装 .NET Framework 4.6.2 。\r\n请手动安装并重试。"), TEXT("错误"), MB_ICONERROR | MB_OK);return 0;
                case 1603:
					MessageBox(NULL, TEXT("安装 .NET Framework 4.6.2 失败，安装期间发生致命错误。\r\n请手动安装并重试。"), TEXT("错误"), MB_ICONERROR | MB_OK);return 0;
                case 5100:
                    MessageBox(NULL, TEXT("安装 .NET Framework 4.6.2 失败，用户计算机不满足系统要求。\r\n请手动安装并重试。"), TEXT("错误"), MB_ICONERROR | MB_OK);return 0;
                default:
                    MessageBox(NULL, TEXT("安装 .NET Framework 4.6.2 失败。"), TEXT("错误"), MB_ICONERROR | MB_OK);return 0;
                case 0:
                    ;// 安装成功，继续执行后续操作
            }
        }
    }

    BOOL hasFiles = FALSE;
    WIN32_FIND_DATA ffd;
    TCHAR szSearchPath[] = TEXT(".\\Profile\\*");
    HANDLE hFind = FindFirstFile(szSearchPath, &ffd);
    if (hFind != INVALID_HANDLE_VALUE)
    {
        do
        {
            if (lstrcmp(ffd.cFileName, TEXT(".")) == 0 || lstrcmp(ffd.cFileName, TEXT("..")) == 0)
                continue;
            if (!(ffd.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY))
            {
                hasFiles = TRUE;
                break;
            }
        } while (FindNextFile(hFind, &ffd));
        FindClose(hFind);
    }
    if (!hasFiles)
        ShellExecute(nullptr, TEXT("open"), TEXT(".\\bin\\SFCaller.PnP.exe"), TEXT("--first-time-info"), NULL, SW_SHOWNORMAL);
    else
        ShellExecute(nullptr, TEXT("open"), TEXT(".\\bin\\SFCaller.PnP.exe"), NULL, NULL, SW_SHOWNORMAL);
	return 0;
}