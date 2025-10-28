-- Migration: Add SyncHours field to PowerOfficeConfiguration table
-- Date: 2025-09-29 15:20
-- Description: Adds SyncHours bit field to control whether hour synchronization should happen

ALTER TABLE PowerOfficeConfiguration 
ADD SyncHours bit NULL
GO

-- Set default value to false for existing records
UPDATE PowerOfficeConfiguration 
SET SyncHours = 0 
WHERE SyncHours IS NULL
GO