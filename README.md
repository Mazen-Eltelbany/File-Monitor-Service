# FileMonitoringWindowsService

A lightweight Windows Service built with C#/.NET that watches a source directory for new files, renames each incoming file to a unique GUID (preserving its extension), and moves it into a destination directory. All activity is logged to a text log file.

## Features

- 📁 **Real-time folder monitoring** using `FileSystemWatcher`
- 🔑 **GUID-based renaming** — every new file is renamed to a unique identifier before being moved, avoiding filename collisions
- 📦 **Automatic file relocation** from a source folder to a destination folder
- 📝 **Event logging** for file creation, deletion, and rename events, written to a log file (and to the console when run interactively)
- ⚙️ **Configurable paths** via `App.config` — no hardcoded directories
- 🖥️ **Dual mode** — installable as a Windows Service, or runnable directly in a console window for testing (`StartInConsole`)
- 🛡️ **Auto-creates missing directories** for source, destination, and log folders on startup

## How It Works

1. On startup, the service reads three paths from configuration: `SourceFolder`, `DestinationFolder`, and `LogFolder`.
2. It creates any of these directories that don't already exist.
3. A `FileSystemWatcher` is attached to the source folder (non-recursive) and subscribes to three events:
   - **Created** → the new file is renamed to `{Guid}.{originalExtension}` and moved into the destination folder.
   - **Deleted** → logs that a file was removed from the source folder.
   - **Renamed** → logs the old and new file paths.
4. Every event is timestamped and appended to `FileMonitoringLog.txt` inside the configured log folder.

## Requirements

- Windows OS
- .NET Framework (Windows Services target the classic .NET Framework via `System.ServiceProcess`)
- Administrator privileges to install/run as a Windows Service

## Configuration

Add the following keys to your `App.config` (or `FileMonitoringWindowsService.exe.config` after build):

```xml
<configuration>
  <appSettings>
    <add key="SourceFolder" value="C:\FileMonitor\Source" />
    <add key="DestinationFolder" value="C:\FileMonitor\Destination" />
    <add key="LogFolder" value="C:\FileMonitor\Logs" />
  </appSettings>
</configuration>
```

| Key | Description |
|---|---|
| `SourceFolder` | Directory to watch for new files |
| `DestinationFolder` | Directory where renamed files are moved |
| `LogFolder` | Directory where `FileMonitoringLog.txt` is written |

> If any of these settings are missing or empty, the service throws a `ConfigurationErrorsException` on startup.

## Installation

### Build

Build the project in Release mode using Visual Studio or `msbuild`.

### Install as a Windows Service

Using `InstallUtil` (classic .NET Framework):

```powershell
InstallUtil.exe FileMonitoringWindowsService.exe
```

Or register directly with `sc`:

```powershell
sc create FileMonitoringService binPath= "C:\Path\To\FileMonitoringWindowsService.exe"
sc start FileMonitoringService
```

### Uninstall

```powershell
sc stop FileMonitoringService
sc delete FileMonitoringService
```

## Running in Console Mode (for testing)

Instead of installing it as a service, you can call `StartInConsole()` from a console entry point to run and stop it interactively:

```csharp
var service = new FileMonitoringWindowsService();
service.StartInConsole();
```

This starts the watcher, waits for **Enter** to stop it, and logs both to the log file and the console (`Environment.UserInteractive`).

## Logging

Each log entry follows this format:

```
[yyyy-MM-dd hh:mm:ss] <message>
```

Example:

```
[2026-07-08 03:15:42] Service Started
[2026-07-08 03:16:05] File Detected:C:\FileMonitor\Source\report.pdf
[2026-07-08 03:16:05] File Moved:C:\FileMonitor\Source\report.pdf->C:\FileMonitor\Destination\3f2b1a9e-....pdf
[2026-07-08 03:20:11] File Deleted:C:\FileMonitor\Source\old.txt
```

## Known Limitations / Notes

- Monitoring is **non-recursive** (`IncludeSubdirectories = false`) — files in subfolders of the source directory are not watched.
- If a file with the same generated GUID name already exists at the destination (astronomically unlikely), `File.Move` will throw and the error is caught and logged rather than crashing the service.
- Rapid file writes (e.g., large files still being copied into the source folder) can trigger `Created` before the file is fully written, which may cause a move failure — this is logged but not retried.

## Author

**Mazen Eltelbany**