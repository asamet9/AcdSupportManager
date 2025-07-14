-- =============================================
-- Script: 06_AddThemeSupport.sql
-- Description: Add Theme column to Users table and set default themes
-- =============================================

USE AcdSupportManager;
GO

-- Add Theme column to Users table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'Theme')
BEGIN
    ALTER TABLE Users ADD Theme NVARCHAR(50) NOT NULL DEFAULT 'default';
    PRINT 'Theme column added to Users table.';
END
ELSE
BEGIN
    PRINT 'Theme column already exists in Users table.';
END
GO

-- Update existing users to have default theme if they don't have one
UPDATE Users 
SET Theme = 'default' 
WHERE Theme IS NULL OR Theme = '';

PRINT 'All users updated with default theme.';
GO

PRINT 'Theme support setup completed successfully.';
GO 

ALTER TABLE DeployFiles ADD IsDeleted BIT NOT NULL DEFAULT 0; 