-- =============================================
-- Script: 07_CreateCustomerTables.sql (Merged with AddFileSizeToDocumentFiles)
-- Description: Create Customers and DocumentFiles tables for customer management system
--              Add FileSizeInBytes and IsDeleted columns to DocumentFiles
-- =============================================

USE AcdSupportManager;
GO

-- Create Customers table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Customers' AND xtype='U')
BEGIN
    CREATE TABLE Customers (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Company NVARCHAR(100) NOT NULL,
        CustomersName NVARCHAR(100) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Representative NVARCHAR(100) NULL,
        PhoneNumber NVARCHAR(20) NULL,
        CONSTRAINT UK_Customers_Company UNIQUE (Company),
        CONSTRAINT UK_Customers_CustomersName UNIQUE (CustomersName)
    );
    PRINT 'Customers table created successfully.';
END
ELSE
BEGIN
    PRINT 'Customers table already exists.';
END
GO

-- Create DocumentFiles table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DocumentFiles' AND xtype='U')
BEGIN
    CREATE TABLE DocumentFiles (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FileName NVARCHAR(255) NOT NULL,
        FilePath NVARCHAR(500) NOT NULL,
        UploadedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CustomerId INT NOT NULL,
        UploadedByUserId INT NOT NULL,
        FileSizeInBytes BIGINT NULL,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CONSTRAINT FK_DocumentFiles_CustomerId FOREIGN KEY (CustomerId) REFERENCES Customers(Id) ON DELETE CASCADE,
        CONSTRAINT FK_DocumentFiles_UploadedByUserId FOREIGN KEY (UploadedByUserId) REFERENCES Users(Id)
    );
    PRINT 'DocumentFiles table created successfully.';
END
ELSE
BEGIN
    PRINT 'DocumentFiles table already exists.';
END
GO

-- Add FileSizeInBytes column if it doesn't exist (idempotent)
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

-- Add IsDeleted column if it doesn't exist (idempotent)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'DocumentFiles' AND COLUMN_NAME = 'IsDeleted')
BEGIN
    ALTER TABLE DocumentFiles 
    ADD IsDeleted BIT NOT NULL DEFAULT 0;
    PRINT 'IsDeleted column added to DocumentFiles table';
END
ELSE
BEGIN
    PRINT 'IsDeleted column already exists in DocumentFiles table';
END
GO

-- Insert sample customers (only if no customers exist)
IF NOT EXISTS (SELECT 1 FROM Customers)
BEGIN
    INSERT INTO Customers (Company, CustomersName, Representative, PhoneNumber, CreatedAt) VALUES
    ('ABC Teknoloji A.Ş.', 'ABC Teknoloji', 'Ahmet Yılmaz', '+90 212 555 0101', GETUTCDATE()),
    ('XYZ Yazılım Ltd.', 'XYZ Yazılım', 'Fatma Demir', '+90 216 555 0202', GETUTCDATE()),
    ('Delta Sistemler', 'Delta Sistemler', 'Mehmet Kaya', '+90 232 555 0303', GETUTCDATE()),
    ('Omega Çözümler', 'Omega Çözümler', 'Ayşe Özkan', '+90 224 555 0404', GETUTCDATE()),
    ('Beta Teknoloji', 'Beta Teknoloji', 'Ali Çelik', '+90 242 555 0505', GETUTCDATE());
    PRINT 'Sample customers inserted successfully.';
END
ELSE
BEGIN
    PRINT 'Customers already exist, skipping sample data insertion.';
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Customers_IsActive')
BEGIN
    CREATE INDEX IX_Customers_IsActive ON Customers(IsActive);
    PRINT 'Index IX_Customers_IsActive created successfully.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Customers_CreatedAt')
BEGIN
    CREATE INDEX IX_Customers_CreatedAt ON Customers(CreatedAt);
    PRINT 'Index IX_Customers_CreatedAt created successfully.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DocumentFiles_CustomerId')
BEGIN
    CREATE INDEX IX_DocumentFiles_CustomerId ON DocumentFiles(CustomerId);
    PRINT 'Index IX_DocumentFiles_CustomerId created successfully.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DocumentFiles_UploadedAt')
BEGIN
    CREATE INDEX IX_DocumentFiles_UploadedAt ON DocumentFiles(UploadedAt);
    PRINT 'Index IX_DocumentFiles_UploadedAt created successfully.';
END

PRINT 'Customer tables setup completed successfully!';
GO 