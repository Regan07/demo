-- Migration: Add Supplier_Number column to Customer table
-- Date: 2025-01-16
-- Description: Adds nullable Supplier_Number field to Customer table to support separate numbering for customers and suppliers in ERP integrations

-- Add Supplier_Number column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Customer]') AND name = 'Supplier_Number')
BEGIN
    ALTER TABLE [dbo].[Customer]
    ADD [Supplier_Number] INT NULL;
    
    PRINT 'Supplier_Number column added successfully to Customer table';
END
ELSE
BEGIN
    PRINT 'Supplier_Number column already exists in Customer table';
END
GO
