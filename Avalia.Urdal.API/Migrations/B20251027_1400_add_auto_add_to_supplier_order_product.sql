-- Migration: Add AutoAddToSupplierOrder field to Product table
-- Date: 2025-10-27 14:00
-- Description: Adds AutoAddToSupplierOrder bit field to Product table to enable automatic addition of products to supplier orders
--              When a product is marked with AutoAddToSupplierOrder=true, it will be automatically added to supplier orders
--              for any supplier that exists in the product's ProductSupplier records

-- Check if column doesn't exist before adding
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Product') AND name = 'AutoAddToSupplierOrder')
BEGIN
    ALTER TABLE Product 
    ADD AutoAddToSupplierOrder BIT NULL DEFAULT 0
    
    PRINT 'AutoAddToSupplierOrder column added to Product table'
END
ELSE
BEGIN
    PRINT 'AutoAddToSupplierOrder column already exists in Product table'
END
GO

-- Set default value to false for existing records
UPDATE Product 
SET AutoAddToSupplierOrder = 0 
WHERE AutoAddToSupplierOrder IS NULL
GO

PRINT 'Migration B20251027_1400_add_auto_add_to_supplier_order_product completed successfully'
GO
