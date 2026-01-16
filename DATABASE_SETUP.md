# Database Setup Guide

## SQL Server Connection Issues

If you're experiencing LocalDB connection errors, here are several solutions:

## Option 1: Fix LocalDB (Recommended for Development)

### Check if LocalDB is installed:
```powershell
sqllocaldb info
```

### Start LocalDB manually:
```powershell
sqllocaldb start mssqllocaldb
```

### Create a new LocalDB instance if needed:
```powershell
sqllocaldb create "VideoUploadDB" -s
```

### Update connection string in appsettings.json:
```json
"DefaultConnection": "Server=(localdb)\\VideoUploadDB;Database=VideoUploadDB;Trusted_Connection=True;MultipleActiveResultSets=true"
```

## Option 2: Use SQL Server Express

If you have SQL Server Express installed:

1. Update `appsettings.json`:
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=VideoUploadDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

2. Make sure SQL Server Express is running:
   - Open Services (services.msc)
   - Find "SQL Server (SQLEXPRESS)" or "SQL Server (MSSQLSERVER)"
   - Start the service if it's stopped

## Option 3: Use SQL Server Developer Edition

1. Download SQL Server Developer Edition (free) from Microsoft
2. Install and configure
3. Update connection string:
```json
"DefaultConnection": "Server=localhost;Database=VideoUploadDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

## Option 4: Use In-Memory Database (Temporary - Data Lost on Restart)

For quick testing, you can temporarily use an in-memory database:

1. Update `Program.cs`:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("VideoUploadDB"));
```

**Note**: This is only for testing. All data will be lost when the application restarts.

## Option 5: Use SQLite (Alternative)

1. Install SQLite package:
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

2. Update `Program.cs`:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=VideoUpload.db"));
```

3. Update `appsettings.json`:
```json
"DefaultConnection": "Data Source=VideoUpload.db"
```

## Troubleshooting Steps

### 1. Check SQL Server Services
```powershell
Get-Service | Where-Object {$_.DisplayName -like "*SQL*"}
```

### 2. Check LocalDB Status
```powershell
sqllocaldb info mssqllocaldb
```

### 3. Restart LocalDB
```powershell
sqllocaldb stop mssqllocaldb
sqllocaldb start mssqllocaldb
```

### 4. Check Firewall
Make sure Windows Firewall isn't blocking SQL Server connections.

### 5. Verify Connection String Format
- Use double backslashes: `(localdb)\\mssqllocaldb`
- Or use single backslash with @: `@"(localdb)\mssqllocaldb"`

## Quick Fix: Reinstall LocalDB

If LocalDB is corrupted:

1. Uninstall LocalDB from Windows Features
2. Reinstall via Visual Studio Installer
   - Modify Visual Studio installation
   - Select "Individual Components"
   - Check "SQL Server Express LocalDB"

## Recommended for Production

For production environments, use:
- Azure SQL Database
- SQL Server on a dedicated server
- AWS RDS SQL Server

Update connection string accordingly with proper credentials.
