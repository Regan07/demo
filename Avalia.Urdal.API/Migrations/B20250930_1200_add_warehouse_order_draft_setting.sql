-- Migration: Add SetWarehouseOrderStatusToDraftOnCreatingFromSaleOrder field to SystemConfiguration table
-- Date: 2025-09-30 12:00
-- Description: Adds SetWarehouseOrderStatusToDraftOnCreatingFromSaleOrder bit field to control warehouse order status when creating from sale order

ALTER TABLE SystemConfiguration 
ADD SetWarehouseOrderStatusToDraftOnCreatingFromSaleOrder bit NULL DEFAULT 0
GO

-- Set default value to false for existing records
UPDATE SystemConfiguration 
SET SetWarehouseOrderStatusToDraftOnCreatingFromSaleOrder = 0 
WHERE SetWarehouseOrderStatusToDraftOnCreatingFromSaleOrder IS NULL
GO