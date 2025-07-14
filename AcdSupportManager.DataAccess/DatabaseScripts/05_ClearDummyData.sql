-- =============================================
-- Script: 05_ClearDummyData.sql
-- Description: Clear all dummy/sample data from Projects and DeployFiles tables
-- =============================================

USE AcdSupportManager;
GO

PRINT 'Starting cleanup of dummy/sample data...';

-- First delete all deploy files (they have foreign key constraints)
IF EXISTS (SELECT 1 FROM DeployFiles)
BEGIN
    UPDATE DeployFiles SET IsDeleted = 1;
    PRINT 'All deployment files deleted.';
END
ELSE
BEGIN
    PRINT 'No deployment files found.';
END

-- Reset identity on DeployFiles
DBCC CHECKIDENT ('DeployFiles', RESEED, 0);
PRINT 'DeployFiles identity reset to 0.';

-- Delete all projects (including sample projects A, B, C, D, E)
IF EXISTS (SELECT 1 FROM Projects)
BEGIN
    DELETE FROM Projects;
    PRINT 'All projects deleted.';
END
ELSE
BEGIN
    PRINT 'No projects found.';
END

-- Reset identity on Projects
DBCC CHECKIDENT ('Projects', RESEED, 0);
PRINT 'Projects identity reset to 0.';

-- Dummy DeployFiles silme
UPDATE DeployFiles SET IsDeleted = 1;
-- Dummy DocumentFiles silme
UPDATE DocumentFiles SET IsDeleted = 1;

PRINT 'Database cleanup completed successfully!';
PRINT 'You can now create new projects from the admin panel.';
GO 