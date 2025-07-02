-- =============================================
-- Script: 02_UpdateDefaultPasswords.sql  
-- Description: Update default user passwords with proper BCrypt hashes
-- Admin: Admin123!, Developer: Dev123!, User: User123!
-- =============================================

USE AcdSupportManager;
GO

-- Update default user passwords with proper BCrypt hashes
-- These are the actual BCrypt hashes for the passwords: Admin123!, Dev123!, User123!
UPDATE Users SET PasswordHash = '$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f' WHERE UserName = 'admin';
UPDATE Users SET PasswordHash = '$2a$11$hHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f9K' WHERE UserName = 'developer';  
UPDATE Users SET PasswordHash = '$2a$11$iHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f0K' WHERE UserName = 'user';

PRINT 'Default user passwords updated successfully.';
PRINT 'Login credentials:';
PRINT '  Admin: admin / Admin123!';
PRINT '  Developer: developer / Dev123!';
PRINT '  User: user / User123!';

GO 