# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run Commands

```bash
dotnet restore       # Restore NuGet dependencies
dotnet build         # Build the project
dotnet run           # Run as console application
dotnet publish --runtime win-x64  # Publish self-contained Windows x64 binary
```

No test framework is currently configured in this project.

## Architecture

This is a .NET Worker Service (target: `net10.0`) that watches a local folder for new files and uploads them to FTP and/or SFTP servers. It is designed to run as a Windows service (`UseWindowsService()`) but also works as a console app.

### Core Flow

1. **Program.cs** — Entry point. Configures DI: binds `AppSettings` from config, registers `IFtpService`/`ISftpService` as scoped services, adds the `Worker` as a hosted service.
2. **Worker.cs** — `BackgroundService` that creates a `FileSystemWatcher` on `AppSettings.WatchedFolder`. On file creation, it matches the file against `FtpRemote.FilesToWatch` and `SftpRemote.FilesToWatch` (by exact name or wildcard extension), then delegates upload to the appropriate service. After upload, files are either deleted or renamed with a date stamp based on `DeleteAfterUpload`.
3. **Services/FtpService.cs** — Uses `FluentFTP` to upload files via FTP.
4. **Services/SftpService.cs** — Uses `SSH.NET` (`Renci.SshNet`) to upload files via SFTP.
5. **AppSettings.cs** — Configuration model with `WatchedFolder`, `DeleteAfterUpload`, and two `RemoteConnection` objects (`FtpRemote`, `SftpRemote`) each containing address, credentials, file filters, and remote directory.
6. **FileExtensions.cs** — Extension method `AppendTimeStamp` that renames uploaded files with a date suffix and cleans up files older than 7 days.

### Key Dependencies

- **FluentFTP** — FTP client library
- **SSH.NET** (`Renci.SshNet`) — SFTP client library
- **Microsoft.Extensions.Hosting.WindowsServices** — Windows service hosting

### Configuration

All runtime config is in `appsettings.json` under the `AppSettings` section. Sensitive credentials can use .NET User Secrets (UserSecretsId is configured in the csproj).

### Debugging Tools

The `tools/` directory contains bundled test servers: FileZilla FTP Server and Rebex Tiny SFTP Server.
