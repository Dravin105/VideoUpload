# VideoUpload - YouTube-like Video Platform

A comprehensive video upload and sharing platform built with ASP.NET Core MVC and SQL Server.

## Features

### 🎥 Video Management
- Video upload with metadata (Title, Description, Thumbnail, Category, Tags, Privacy)
- Video viewing with player
- Video editing and deletion
- Privacy settings (Public, Private, Unlisted)

### ❤️ Like/Dislike System
- Like and dislike videos
- Toggle system (like → remove → dislike)
- One like/dislike per user per video
- Real-time like/dislike count updates

### 💬 Comments System
- Add, edit, and delete comments
- Reply to comments (nested comments)
- Like comments
- Pin comments (video owner only)
- Report comments

### 👁️ Views System
- View count tracking
- Unique view tracking (1 view per user per hour)
- Anonymous user tracking via cookies

### 🔔 Subscribe System
- Subscribe/Unsubscribe to channels
- Subscriber count display
- Notification bell (ready for future implementation)

### 📂 Playlist System
- Create playlists
- Add/Remove videos from playlists
- Public/Private playlists
- Playlist management

### 🔍 Search & Filter
- Search by title, description, and tags
- Filter by category
- Filter by date range
- Sort by views, likes, or date

### 📊 Creator Dashboard
- Total views, likes, comments
- Subscriber count
- Top videos
- Recent videos
- Analytics overview

### ⚠️ Report/Block System
- Report videos and comments
- Block users (Admin only)
- Content moderation

### 🔐 User System
- User registration and login
- Profile editing
- Channel pages
- User authentication with ASP.NET Identity

### ⚙️ Admin Panel
- Video management
- User management (block/unblock)
- Content moderation
- Report handling

## Technology Stack

- **Backend**: ASP.NET Core MVC 8.0
- **Database**: SQL Server
- **Authentication**: ASP.NET Identity
- **Frontend**: Bootstrap 5, jQuery
- **Icons**: Font Awesome

## Setup Instructions

1. **Prerequisites**
   - .NET 8.0 SDK
   - SQL Server (LocalDB or SQL Server Express)
   - Visual Studio 2022 or VS Code

2. **Database Configuration**
   - Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=VideoUploadDB;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Run Migrations**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   
   Or the database will be created automatically on first run.

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Default Admin Account**
   - Email: `admin@videoupload.com`
   - Password: `Admin@123`

## File Upload Configuration

Video and thumbnail upload settings are configured in `appsettings.json`:
- Max video size: 1GB
- Allowed video formats: MP4, AVI, MOV, WMV, FLV, WEBM
- Max thumbnail size: 5MB
- Allowed thumbnail formats: JPG, JPEG, PNG, GIF

## Project Structure

```
VideoUpload/
├── Controllers/          # MVC Controllers
├── Models/              # Data Models
├── Views/               # Razor Views
├── Data/                # DbContext and Data Access
├── wwwroot/             # Static files (CSS, JS, uploads)
└── Program.cs           # Application entry point
```

## Future Enhancements

- 💰 Monetization features (Ads, Membership, Super Chat, Sponsorship)
- 🔔 Real-time notifications
- 📱 Mobile app support
- 🎬 Video processing and transcoding
- 📈 Advanced analytics
- 🌐 Multi-language support

## License

This project is open source and available for educational purposes.
