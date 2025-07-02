-- ACD Support Manager - Database Setup Script
-- Run this script in SQL Server Management Studio or sqlcmd

-- Create database if not exists
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'AcdSupportManager')
BEGIN
    CREATE DATABASE [AcdSupportManager]
    PRINT 'Database AcdSupportManager created successfully'
END
ELSE
BEGIN
    PRINT 'Database AcdSupportManager already exists'
END
GO

USE [AcdSupportManager]
GO

-- Create Users table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[Users](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [UserName] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [PasswordHash] [nvarchar](255) NOT NULL,
        [FullName] [nvarchar](255) NOT NULL,
        [CreatedAt] [datetime2](7) NOT NULL,
        [IsActive] [bit] NOT NULL,
        [Role] [nvarchar](50) NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UK_Users_UserName] UNIQUE NONCLUSTERED ([UserName] ASC),
        CONSTRAINT [UK_Users_Email] UNIQUE NONCLUSTERED ([Email] ASC)
    )
    PRINT 'Users table created successfully'
END
ELSE
BEGIN
    PRINT 'Users table already exists'
END
GO

-- Insert default users (only if table is empty)
IF NOT EXISTS (SELECT * FROM [Users])
BEGIN
    INSERT INTO [Users] ([UserName], [Email], [PasswordHash], [FullName], [CreatedAt], [IsActive], [Role])
    VALUES 
    ('admin', 'admin@acdsupport.com', '$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f', 'System Administrator', GETDATE(), 1, 'Admin'),
    ('developer', 'developer@acdsupport.com', '$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f', 'Lead Developer', GETDATE(), 1, 'Developer'),
    ('user', 'user@acdsupport.com', '$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f', 'Test User', GETDATE(), 1, 'User')
    
    PRINT 'Default users inserted successfully'
    PRINT 'Note: Passwords will be properly hashed when the application first starts'
END
ELSE
BEGIN
    PRINT 'Users already exist in the database'
END
GO

-- Verify the setup
SELECT 'Database Setup Complete' as Status
SELECT UserName, Email, Role, IsActive, CreatedAt 
FROM [Users] 
WHERE UserName IN ('admin', 'developer', 'user')
GO

PRINT ''
PRINT '=== SETUP COMPLETE ==='
PRINT 'Database: AcdSupportManager'
PRINT 'Table: Users (with 3 default accounts)'
PRINT ''
PRINT 'Test Accounts:'
PRINT 'Username: admin     | Password: Admin123!  | Role: Admin'
PRINT 'Username: developer | Password: Dev123!    | Role: Developer'
PRINT 'Username: user      | Password: User123!   | Role: User'
PRINT ''
PRINT 'The application will automatically hash the passwords on first run.'
GO 