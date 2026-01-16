# Setup Guide - VideoUpload Platform

## Quick Start

### 1. Prerequisites
- .NET 8.0 SDK installed
- SQL Server (LocalDB comes with Visual Studio) or SQL Server Express
- Visual Studio 2022 or VS Code with C# extension

### 2. Database Setup

The application uses Entity Framework Core with SQL Server. The database will be created automatically on first run, or you can use migrations:

```bash
# Install EF Core tools (if not already installed)
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

### 3. Configuration

Update `appsettings.json` with your SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=VideoUploadDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

For SQL Server Express, use:
```
Server=localhost\\SQLEXPRESS;Database=VideoUploadDB;Trusted_Connection=True;MultipleActiveResultSets=true
```

### 4. Run the Application

```bash
dotnet restore
dotnet build
dotnet run
```

Or use Visual Studio:
- Open the solution
- Press F5 to run

### 5. Default Admin Account

On first run, an admin account is automatically created:
- **Email**: `admin@videoupload.com`
- **Password**: `Admin@123`

**Important**: Change this password after first login!

### 6. File Upload Directories

The application will automatically create upload directories:
- `wwwroot/uploads/videos/` - For video files
- `wwwroot/uploads/thumbnails/` - For thumbnail images

Make sure these directories have write permissions.

## Features Overview

### User Features
- ✅ User Registration & Login
- ✅ Profile Management
- ✅ Channel Pages
- ✅ Video Upload (with metadata)
- ✅ Video Viewing
- ✅ Like/Dislike Videos
- ✅ Comment System (with replies)
- ✅ Subscribe to Channels
- ✅ Create & Manage Playlists
- ✅ Search & Filter Videos
- ✅ Report Videos/Comments

### Creator Features
- ✅ Creator Dashboard
- ✅ Video Analytics (Views, Likes, Comments)
- ✅ Subscriber Count
- ✅ Edit/Delete Videos
- ✅ Pin Comments

### Admin Features
- ✅ Admin Dashboard
- ✅ Manage Videos
- ✅ Manage Users (Block/Unblock)
- ✅ Handle Reports
- ✅ Content Moderation

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server is running
- Check connection string in `appsettings.json`
- Verify SQL Server authentication mode

### File Upload Issues
- Check directory permissions for `wwwroot/uploads/`
- Verify file size limits in `appsettings.json`
- Ensure sufficient disk space

### Identity Issues
- Clear browser cookies
- Check if database migrations ran successfully
- Verify Identity configuration in `Program.cs`

## Next Steps

1. **Create your first user account** - Register a new account
2. **Upload a video** - Test the upload functionality
3. **Explore features** - Try likes, comments, playlists
4. **Customize** - Modify styling, add features

## Production Deployment

Before deploying to production:

1. Change default admin password
2. Update connection string to production database
3. Configure HTTPS
4. Set up proper file storage (consider Azure Blob Storage or AWS S3)
5. Configure CORS if needed
6. Set up logging and monitoring
7. Review security settings
8. Enable rate limiting
9. Configure CDN for static files
10. Set up backup strategy

## Support

For issues or questions, check the README.md file or review the code comments.
