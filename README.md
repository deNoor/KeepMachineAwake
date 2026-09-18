## KeepMachineAwake

[![GitHub Release](https://img.shields.io/github/v/release/denoor/KeepMachineAwake?style=flat-square)](https://github.com/deNoor/KeepMachineAwake/releases/latest)

Requires Windows 7+ (x64).

This tiny program prevents Windows system and display inactivity timeouts from triggering.\
It runs as an icon in the notification area (system tray). Right-click to open the context menu, or double-click to enable or disable it.

Useful if you want to keep your computer awake temporarily without changing its timeout settings. You can still lock your computer, turn off the display, or put it to sleep manually.\
Please remember that when the program is enabled, Windows will not automatically lock your computer when it is idle while you are away.

Does not consume CPU; only sets [ThreadExecutionState](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-setthreadexecutionstate).

Use `--inactive` argument to start in disabled state. 

### Download

Available from the [Releases](https://github.com/deNoor/KeepMachineAwake/releases/latest) page:
- _KeepMachineAwake_: Uses modern .NET but requires the .NET Desktop Runtime to be installed. If it is not installed, you will be redirected to the download page.
- _KeepMachineAwakeFw_: Uses .NET Framework 4.8, which comes preinstalled with Windows.
