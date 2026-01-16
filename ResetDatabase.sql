-- SQL Script to drop all tables and reset database
-- Run this in SQL Server Management Studio if migration fails

USE [Video]
GO

-- Drop foreign key constraints first, then tables
IF OBJECT_ID('FK_Comments_Videos_VideoId', 'F') IS NOT NULL
    ALTER TABLE [Comments] DROP CONSTRAINT [FK_Comments_Videos_VideoId]
GO

IF OBJECT_ID('FK_Comments_Comments_ParentCommentId', 'F') IS NOT NULL
    ALTER TABLE [Comments] DROP CONSTRAINT [FK_Comments_Comments_ParentCommentId]
GO

IF OBJECT_ID('FK_Comments_AspNetUsers_UserId', 'F') IS NOT NULL
    ALTER TABLE [Comments] DROP CONSTRAINT [FK_Comments_AspNetUsers_UserId]
GO

-- Drop tables in reverse order of dependencies
IF OBJECT_ID('CommentReports', 'U') IS NOT NULL DROP TABLE [CommentReports]
IF OBJECT_ID('CommentLikes', 'U') IS NOT NULL DROP TABLE [CommentLikes]
IF OBJECT_ID('Comments', 'U') IS NOT NULL DROP TABLE [Comments]
IF OBJECT_ID('VideoReports', 'U') IS NOT NULL DROP TABLE [VideoReports]
IF OBJECT_ID('VideoViews', 'U') IS NOT NULL DROP TABLE [VideoViews]
IF OBJECT_ID('VideoLikes', 'U') IS NOT NULL DROP TABLE [VideoLikes]
IF OBJECT_ID('PlaylistVideos', 'U') IS NOT NULL DROP TABLE [PlaylistVideos]
IF OBJECT_ID('Videos', 'U') IS NOT NULL DROP TABLE [Videos]
IF OBJECT_ID('Playlists', 'U') IS NOT NULL DROP TABLE [Playlists]
IF OBJECT_ID('Subscriptions', 'U') IS NOT NULL DROP TABLE [Subscriptions]
IF OBJECT_ID('AspNetUserTokens', 'U') IS NOT NULL DROP TABLE [AspNetUserTokens]
IF OBJECT_ID('AspNetUserRoles', 'U') IS NOT NULL DROP TABLE [AspNetUserRoles]
IF OBJECT_ID('AspNetUserLogins', 'U') IS NOT NULL DROP TABLE [AspNetUserLogins]
IF OBJECT_ID('AspNetUserClaims', 'U') IS NOT NULL DROP TABLE [AspNetUserClaims]
IF OBJECT_ID('AspNetRoleClaims', 'U') IS NOT NULL DROP TABLE [AspNetRoleClaims]
IF OBJECT_ID('AspNetUsers', 'U') IS NOT NULL DROP TABLE [AspNetUsers]
IF OBJECT_ID('AspNetRoles', 'U') IS NOT NULL DROP TABLE [AspNetRoles]
IF OBJECT_ID('__EFMigrationsHistory', 'U') IS NOT NULL DROP TABLE [__EFMigrationsHistory]
GO

PRINT 'All tables dropped. Now run: dotnet ef database update'
GO
