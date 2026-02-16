-- Add SyncOrderAsOrderToUni field to UniMicroConfiguration table
-- This flag controls whether Orders are synced to UniMicro as Orders (not as Projects)
-- Migration: B20260203_add_SyncOrderAsOrderToUni_to_UniMicroConfiguration
-- Date: 2026-02-03
-- Note: Only one of SyncOrderToUni (for Project sync) or SyncOrderAsOrderToUni can be enabled at a time

IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[UniMicroConfiguration]') 
    AND name = 'SyncOrderAsOrderToUni'
)
BEGIN
    ALTER TABLE [dbo].[UniMicroConfiguration]
    ADD SyncOrderAsOrderToUni BIT NULL DEFAULT 0;
    
    PRINT 'Column SyncOrderAsOrderToUni added to UniMicroConfiguration table successfully.';
END
ELSE
BEGIN
    PRINT 'Column SyncOrderAsOrderToUni already exists in UniMicroConfiguration table.';
END
GO
