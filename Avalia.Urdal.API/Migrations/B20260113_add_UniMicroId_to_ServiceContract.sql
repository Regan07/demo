-- Add UniMicroId field to ServiceContract table for UniMicro integration tracking
-- Migration: B20260113_add_UniMicroId_to_ServiceContract
-- Date: 2026-01-13

IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[ServiceContract]') 
    AND name = 'UniMicroId'
)
BEGIN
    ALTER TABLE [dbo].[ServiceContract]
    ADD UniMicroId INT NULL;
    
    PRINT 'Column UniMicroId added to ServiceContract table successfully.';
END
ELSE
BEGIN
    PRINT 'Column UniMicroId already exists in ServiceContract table.';
END
GO
