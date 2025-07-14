-- Add FileSizeInBytes column to DocumentFiles table
-- This script adds file size tracking to document files

USE AcdSupportManager;
GO

-- Add FileSizeInBytes column if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'DocumentFiles' AND COLUMN_NAME = 'FileSizeInBytes')
BEGIN
    ALTER TABLE DocumentFiles 
    ADD FileSizeInBytes BIGINT NULL;
    
    PRINT 'FileSizeInBytes column added to DocumentFiles table';
END
ELSE
BEGIN
    PRINT 'FileSizeInBytes column already exists in DocumentFiles table';
END
GO

-- Update existing records with file size (if files exist on disk)
-- This is optional and can be run manually if needed
-- UPDATE DocumentFiles 
-- SET FileSizeInBytes = (SELECT DATALENGTH(BulkColumn) FROM OPENROWSET(BULK 'C:\DocumentFiles\Customer_' + CAST(CustomerId AS VARCHAR) + '\' + FilePath, SINGLE_BLOB) AS x)
-- WHERE FileSizeInBytes IS NULL;

PRINT 'DocumentFiles table updated successfully!';
GO 