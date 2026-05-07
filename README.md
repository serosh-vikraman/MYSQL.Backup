# MySQL Database Backup Tool

A robust C# Windows Forms Application (.NET Framework 4.8) for backing up MySQL databases. It supports automatic MySQL detection and securely performs database backups for versions ranging from 5.1 to 8.x.

## Features Let's Review against Requirements:

- **Target Framework:** .NET Framework 4.8 (Supported via `net48` in the SDK `.csproj`).
- **MySQL Detection:** Supports WMI Service checking (looking for `%mysql%` in Win32_Service) and Windows Registry inspection to find `mysqldump.exe`. Fallbacks to standard Program Files paths.
- **MySql.Data:** Used `8.0.33` for widespread compatibility to fetch databases dynamically.
- **UI Structure:** Clean Form built with Credentials, Dropdown for databases, Target folder text path + Browse Button, Progress bar, Log console and Status label. Includes standard options for Procedures, Triggers, Events.
- **Security:** Requires users to input username, and uses a `*` masked password textbox without hardcoding strings. Uses secure Process arguments passed cleanly to mysqldump.
- **Compatibility:** Uses widely compatible `mysqldump` options that are known to work on 5.1 to 8.x versions: `--routines`, `--triggers`, `--events`, `--single-transaction`. 

## How To Build and Run:

1. You can open `MySQLBackup.csproj` using **Visual Studio 2022** and click `Start` / `F5`.
2. Alternatively, if you have the .NET SDK installed, run:
   ```cmd
   dotnet build MySQLBackup.csproj
   dotnet run --project MySQLBackup.csproj
   ```

*Note: You need standard access to the local MySQL service to query `SHOW DATABASES;` and perform mysqldump.*
