# Database Migration Instructions

## Current Issue
The database tables don't exist yet. You need to apply migrations to create them.

## Solution 1: Run Migration Command (Recommended)

Open PowerShell or Command Prompt in the project directory and run:

```bash
cd d:\VideoUpload
dotnet ef database update
```

This will create all the necessary tables in your `Video` database.

## Solution 2: If Migration Command Fails

If the migration command times out or fails, you can try:

1. **Check if migrations folder exists:**
   - Look for a `Migrations` folder in your project
   - If it doesn't exist, run: `dotnet ef migrations add InitialCreate`

2. **Apply migrations manually:**
   ```bash
   dotnet ef database update
   ```

3. **If you get connection errors:**
   - Verify SQL Server Express is running
   - Check the connection string in `appsettings.json`
   - Ensure the database `Video` exists

## Solution 3: Alternative - Let Application Create Tables

The application will automatically apply migrations on startup if you update `DbInitializer.cs` to use `Database.Migrate()` instead of `EnsureCreated()`.

This has already been updated in the code.

## Verify Tables Were Created

After running migrations, you can verify in SQL Server Management Studio:

1. Connect to `DESKTOP-D71NDS6\SQLEXPRESS`
2. Open the `Video` database
3. Check Tables folder - you should see:
   - AspNetUsers
   - AspNetRoles
   - Videos
   - Comments
   - VideoLikes
   - Subscriptions
   - Playlists
   - And other tables

## Troubleshooting

### Error: "No migrations found"
Run: `dotnet ef migrations add InitialCreate`

### Error: "Connection timeout"
- Check SQL Server is running
- Verify connection string
- Try increasing timeout in connection string

### Error: "Invalid object name"
- Tables haven't been created yet
- Run `dotnet ef database update`
