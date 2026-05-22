# Frozen baseline (2026-05-22)

Agreed behavior before further changes. Restore or compare against git tag `baseline-v1`.

## UI flow

```
bell  →  click  →  bell + text (5 seconds)  →  bell
```

## Layout

- **Idle:** Bell on far right, vertically centered.
- **Expanded:** `[bell] [gap] [title + body]` — bell slides left; text appears to the **right** of the bell.
- Window right edge stays on screen right while expanding; width grows leftward.

## Implementation

- `NotificationApp/MainWindow.xaml` — `[bell][text]` column order
- `NotificationApp/MainWindow.xaml.cs` — slide animation, 5s dismiss timer, dummy messages on click

## Run

```powershell
dotnet run
```
