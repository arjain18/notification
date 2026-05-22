# Notification Desktop Widget

A borderless **WPF** (.NET 8) desktop app that shows a bell icon on the **far right**, **vertically centered** of the screen.

## Technology

| Layer | Choice |
|--------|--------|
| Platform | Windows 10/11 |
| Framework | [.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) |
| UI | [WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/) (XAML + C#) |
| Window | Borderless, transparent, topmost overlay |
| Animation | WPF `DoubleAnimation` (position, width, opacity) |
| Icon font | Segoe MDL2 Assets (built into Windows) | When a notification arrives (or you click the icon), it slides left and reveals title and body text that grow vertically, then returns to icon-only after 5 seconds.

## Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run

From the repo folder (`c:\Repo\notification`):

```powershell
dotnet run
```

Or double-click `run.cmd`.

From the `NotificationApp` subfolder:

```powershell
dotnet run --project NotificationApp.csproj
```

**Note:** `dotnet run` prints a short message in Debug mode, then keeps running while the app is open. The bell sits on the **right edge** of the screen (middle height)—not in the system tray. Click it to test. Press **Escape** to exit.

If you see `Couldn't find a project to run`, you are in the wrong folder; use the commands above.

## Layout (on screen, left → right)

```
IDLE:      [🔔]                         ← bell at screen right

EXPANDED:  [🔔]  [gap]  [ title + body ]  ← bell slides left, text to the right of bell
```

## Behavior

- **Idle:** Icon only, no window chrome, transparent background
- **Click icon:** Bell slides left (~900ms), text fades in to the right of the bell, stays 5s, then bell slides back to the right edge
- **Exit:** Right-click the bell → **Exit**, or press **Escape**
- **Dummy messages:** Rotates on each click (RSS/email later)

## Project structure

```
NotificationApp.sln
NotificationApp/
  MainWindow.xaml      # UI layout
  MainWindow.xaml.cs   # Positioning, animations, timers
```
