-- Add EnabledQuarterlyInvoicing field to RentalSetting table
-- Migration: B20251130_1200_add_EnabledQuarterlyInvoicing_to_RentalSetting
-- Date: 2025-11-30
-- Description: Adds a new bit field to control quarterly invoicing feature

IF NOT EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[RentalSettings]') 
    AND name = 'EnabledQuarterlyInvoicing'
)
BEGIN
    ALTER TABLE [dbo].[RentalSettings]
    ADD [EnabledQuarterlyInvoicing] BIT NULL;
    
    PRINT 'Column EnabledQuarterlyInvoicing added to RentalSettings table successfully.';
END
ELSE
BEGIN
    PRINT 'Column EnabledQuarterlyInvoicing already exists in RentalSettings table.';
END
GO
