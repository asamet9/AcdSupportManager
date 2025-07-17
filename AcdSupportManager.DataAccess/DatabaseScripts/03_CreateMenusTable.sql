-- =============================================
-- Script: 03_CreateMenusTable.sql
-- Description: Create Menus table with Controller/Action support and insert default menu items
-- Menu Structure: Home, Projects, Customers, Definitions (with sub-menus only for Definitions)
-- =============================================

USE AcdSupportManager;
GO

-- Create Menus table with Controller/Action support
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Menus' AND xtype='U')
BEGIN
    CREATE TABLE Menus (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        Icon NVARCHAR(50) NOT NULL DEFAULT 'fas fa-circle',
        Url NVARCHAR(500) NOT NULL DEFAULT '#',
        Controller NVARCHAR(100) NULL,
        [Action] NVARCHAR(100) NULL,
        [Order] INT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        RequiredRole NVARCHAR(50) NOT NULL DEFAULT 'User',
        MenuType NVARCHAR(50) NOT NULL DEFAULT 'Navigation',
        ParentId INT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        
        CONSTRAINT FK_Menus_ParentId FOREIGN KEY (ParentId) REFERENCES Menus(Id) ON DELETE NO ACTION
    );
    
    PRINT 'Menus table created successfully.';
END
ELSE
BEGIN
    PRINT 'Menus table already exists.';
END
GO

-- Insert default menu items according to new structure
IF NOT EXISTS (SELECT 1 FROM Menus)
BEGIN
    -- Main navigation menus (Level 1)
    -- Home: User, Developer, Admin can see
    -- Projects: Developer, Admin can see  
    -- Customers: Developer, Admin can see
    -- Definitions: Only Admin can see
    
    INSERT INTO Menus (Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt) VALUES
    ('Home', 'Dashboard and system overview', 'fas fa-home', '/Home/Index', 'Home', 'Index', 1, 1, 'User', 'Navigation', NULL, GETUTCDATE()),
    ('Projects', 'Manage deployment projects', 'fas fa-folder-open', '/Projects/Index', 'Projects', 'Index', 2, 1, 'Developer', 'Navigation', NULL, GETUTCDATE()),
    ('Customers', 'Manage customer information', 'fas fa-building', '/Customers/Index', 'Customers', 'Index', 3, 1, 'Developer', 'Navigation', NULL, GETUTCDATE()),
    ('Definitions', 'System definitions and management', 'fas fa-cog', '/Definitions/Index', 'Definitions', 'Index', 4, 1, 'Admin', 'Navigation', NULL, GETUTCDATE());
    
    -- Get parent ID for Definitions sub-menus
    DECLARE @DefinitionsId INT = (SELECT Id FROM Menus WHERE Name = 'Definitions');
    
    -- Definitions sub-menus (Level 2) - Only Admin can access
    INSERT INTO Menus (Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt) VALUES
    ('Users', 'Manage system users and roles', 'fas fa-users', '/Users/Index', 'Definitions', 'Users', 1, 1, 'Admin', 'Navigation', @DefinitionsId, GETUTCDATE()),
    ('Menus', 'Manage system navigation menus', 'fas fa-sitemap', '/MenuManagement/Index', 'Menus', 'Index', 2, 1, 'Admin', 'Navigation', @DefinitionsId, GETUTCDATE()),
    ('Project management', 'Manage project definitions', 'fas fa-project-diagram', '/ProjectManagement/Index', 'Definitions', 'Projects', 3, 1, 'Admin', 'Navigation', @DefinitionsId, GETUTCDATE()),
    ('Customer management', 'Manage customer definitions', 'fas fa-handshake', '/CustomerManagement/Index', 'CustomerManagement', 'Index', 4, 1, 'Admin', 'Navigation', @DefinitionsId, GETUTCDATE());
    
    PRINT 'Default menu items inserted successfully.';
    PRINT 'Menu Structure:';
    PRINT '  Home (User, Developer, Admin)';
    PRINT '  Projects (Developer, Admin)';
    PRINT '  Customers (Developer, Admin)';
    PRINT '  Definitions (Admin only)';
    PRINT '    ├── Users (Admin)';
    PRINT '    ├── Menus (Admin)';
    PRINT '    ├── Projects (Admin)';
    PRINT '    └── Customers (Admin)';
END
ELSE
BEGIN
    PRINT 'Menu items already exist.';
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Menus_ParentId')
BEGIN
    CREATE INDEX IX_Menus_ParentId ON Menus(ParentId);
    PRINT 'Index IX_Menus_ParentId created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Menus_RequiredRole')
BEGIN
    CREATE INDEX IX_Menus_RequiredRole ON Menus(RequiredRole);
    PRINT 'Index IX_Menus_RequiredRole created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Menus_IsActive_Order')
BEGIN
    CREATE INDEX IX_Menus_IsActive_Order ON Menus(IsActive, [Order]);
    PRINT 'Index IX_Menus_IsActive_Order created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Menus_Controller_Action')
BEGIN
    CREATE INDEX IX_Menus_Controller_Action ON Menus(Controller, [Action]);
    PRINT 'Index IX_Menus_Controller_Action created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Menus_MenuType')
BEGIN
    CREATE INDEX IX_Menus_MenuType ON Menus(MenuType);
    PRINT 'Index IX_Menus_MenuType created.';
END

PRINT 'Menu system setup completed successfully.';
GO 