-- =============================================
-- Script: 04_CreateProjectTables.sql
-- Description: Create Projects and DeployFiles tables for file upload system
-- =============================================

USE AcdSupportManager;
GO

-- Create Projects table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Projects' AND xtype='U')
BEGIN
    CREATE TABLE Projects (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(1000) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CreatedByUserId INT NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        
        CONSTRAINT FK_Projects_CreatedByUserId FOREIGN KEY (CreatedByUserId) REFERENCES Users(Id),
        CONSTRAINT UK_Projects_Name UNIQUE (Name)
    );
    
    PRINT 'Projects table created successfully.';
END
ELSE
BEGIN
    PRINT 'Projects table already exists.';
END
GO

-- Create DeployFiles table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DeployFiles' AND xtype='U')
BEGIN
    CREATE TABLE DeployFiles (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Version NVARCHAR(50) NOT NULL,
        Notes NVARCHAR(2000) NULL,
        FilePath NVARCHAR(500) NOT NULL,
        OriginalFileName NVARCHAR(255) NOT NULL,
        FileSizeInBytes BIGINT NOT NULL,
        UploadedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ProjectId INT NOT NULL,
        UploadedByUserId INT NOT NULL,
        
        CONSTRAINT FK_DeployFiles_ProjectId FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE,
        CONSTRAINT FK_DeployFiles_UploadedByUserId FOREIGN KEY (UploadedByUserId) REFERENCES Users(Id)
    );
    
    PRINT 'DeployFiles table created successfully.';
END
ELSE
BEGIN
    PRINT 'DeployFiles table already exists.';
END
GO

-- Insert sample projects (only if no projects exist)
IF NOT EXISTS (SELECT 1 FROM Projects)
BEGIN
    -- Get user IDs for sample projects
    DECLARE @AdminUserId INT = (SELECT Id FROM Users WHERE UserName = 'admin');
    DECLARE @DeveloperUserId INT = (SELECT Id FROM Users WHERE UserName = 'developer');
    
    IF @AdminUserId IS NOT NULL AND @DeveloperUserId IS NOT NULL
    BEGIN
        INSERT INTO Projects (Name, Description, CreatedAt, CreatedByUserId, IsActive) VALUES
        ('Project A', 'Main web application deployment project', GETUTCDATE(), @AdminUserId, 1),
        ('Project B', 'Mobile application backend services', GETUTCDATE(), @DeveloperUserId, 1),
        ('Project C', 'Database migration and maintenance scripts', GETUTCDATE(), @AdminUserId, 1),
        ('Project D', 'Third-party integration services', GETUTCDATE(), @DeveloperUserId, 1),
        ('Project E', 'Monitoring and logging infrastructure', GETUTCDATE(), @AdminUserId, 1);
        
        PRINT 'Sample projects inserted successfully.';
        PRINT 'Projects created:';
        PRINT '  - Project A (Web Application)';
        PRINT '  - Project B (Mobile Backend)';
        PRINT '  - Project C (Database Scripts)';
        PRINT '  - Project D (Integration Services)';
        PRINT '  - Project E (Monitoring Infrastructure)';
    END
    ELSE
    BEGIN
        PRINT 'Warning: Could not find admin or developer users for sample projects.';
    END
END
ELSE
BEGIN
    PRINT 'Projects already exist.';
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Projects_CreatedByUserId')
BEGIN
    CREATE INDEX IX_Projects_CreatedByUserId ON Projects(CreatedByUserId);
    PRINT 'Index IX_Projects_CreatedByUserId created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Projects_IsActive')
BEGIN
    CREATE INDEX IX_Projects_IsActive ON Projects(IsActive);
    PRINT 'Index IX_Projects_IsActive created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DeployFiles_ProjectId')
BEGIN
    CREATE INDEX IX_DeployFiles_ProjectId ON DeployFiles(ProjectId);
    PRINT 'Index IX_DeployFiles_ProjectId created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DeployFiles_UploadedByUserId')
BEGIN
    CREATE INDEX IX_DeployFiles_UploadedByUserId ON DeployFiles(UploadedByUserId);
    PRINT 'Index IX_DeployFiles_UploadedByUserId created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DeployFiles_UploadedAt')
BEGIN
    CREATE INDEX IX_DeployFiles_UploadedAt ON DeployFiles(UploadedAt DESC);
    PRINT 'Index IX_DeployFiles_UploadedAt created.';
END

PRINT 'Project and DeployFiles system setup completed successfully.';
GO 