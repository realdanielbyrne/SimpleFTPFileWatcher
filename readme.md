# SimpleFtpFileWatcher

A lightweight .NET Worker Service that monitors a local directory for new files and automatically uploads them to FTP and/or SFTP servers. After upload, files are either deleted or renamed with a date stamp. Designed to run as a Windows service or as a console application.

## Features

- Watch a local folder for newly created files
- Upload to FTP (via FluentFTP) and/or SFTP (via SSH.NET) servers simultaneously
- Filter by specific filenames or wildcard extensions (e.g., `*.txt`, `*.csv`)
- Optionally delete files after upload, or rename them with a date stamp
- Automatic cleanup of renamed files older than 7 days
- Runs as a Windows service or standalone console app

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later

## Getting Started

Restore dependencies and build:

```bash
dotnet restore
dotnet build
```

Run as a console application:

```bash
dotnet run
```

## Configuration

All settings are in `appsettings.json` under the `AppSettings` section. Sensitive credentials can alternatively be stored using [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets).

```json
"AppSettings": {
  "DeleteAfterUpload": "False",
  "WatchedFolder": "c:\\watched",
  "FtpRemote": {
    "Address": "127.0.0.1",
    "Username": "tester",
    "Password": "password",
    "Type": "ftp",
    "FilesToWatch": ["*.txt"],
    "RemoteDirectory": ""
  },
  "SftpRemote": {
    "Address": "127.0.0.1",
    "Username": "tester",
    "Password": "password",
    "Type": "sftp",
    "FilesToWatch": ["*.csv"],
    "RemoteDirectory": ""
  }
}
```

| Setting | Description |
|---------|-------------|
| `DeleteAfterUpload` | When `True`, deletes the local file after a successful upload. When `False`, renames it with a date stamp (e.g., `report.20240115`). |
| `WatchedFolder` | Absolute path to the local directory to monitor for new files. |
| `FtpRemote` / `SftpRemote` | Connection details for each remote server. Leave `Address` empty to disable a protocol. |
| `Address` | Hostname or IP of the remote server. |
| `Username` / `Password` | Credentials for the remote server. |
| `FilesToWatch` | Array of filenames or wildcard patterns (e.g., `["*.txt", "report.csv"]`) to match against new files. |
| `RemoteDirectory` | Directory on the remote server to upload into. Leave empty for the root directory. |

## Publishing as a Windows Service

Build a self-contained executable:

```bash
dotnet publish --runtime win-x64
```

Then from an **elevated** command prompt, install and manage the service:

```bash
sc create SimpleFtpFileWatcher binpath="{full path to publish folder}\SimpleFtpFileWatcher.exe"
sc start SimpleFtpFileWatcher
sc stop SimpleFtpFileWatcher
sc delete SimpleFtpFileWatcher
```

## Development

### Debugging Tools

The `tools/` directory includes bundled test servers for local development:

1. [FileZilla FTP Server](https://filezilla-project.org/download.php?type=server) — FTP testing
2. [Rebex Tiny SFTP Server](https://labs.rebex.net/tiny-sftp-server) — SFTP testing

## License

MIT License - Copyright (c) 2020 Daniel Byrne. See [LICENSE](readme.md#license) for details.

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
