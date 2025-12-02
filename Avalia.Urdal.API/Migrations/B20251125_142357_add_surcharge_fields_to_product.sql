-- Migration: B20251125_142357_add_surcharge_fields_to_product
-- Description: Add surcharge fields to Product table
-- Date: 2025-11-25

-- Check if columns don't exist before adding them
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Product') AND name = 'SurchargeType')
BEGIN
    ALTER TABLE [dbo].[Product] ADD [SurchargeType] NVARCHAR(255) NULL;
END;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Product') AND name = 'SurchargeValue')
BEGIN
    ALTER TABLE [dbo].[Product] ADD [SurchargeValue] DECIMAL(18, 2) NULL;
END;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Product') AND name = 'SurchargeLimit')
BEGIN
    ALTER TABLE [dbo].[Product] ADD [SurchargeLimit] DECIMAL(18, 2) NULL;
END;
