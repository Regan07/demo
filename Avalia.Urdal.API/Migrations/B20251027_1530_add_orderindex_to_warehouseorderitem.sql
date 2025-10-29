-- Migration: B20251027_1530_add_orderindex_to_warehouseorderitem
-- Description: Add OrderIndex column to WarehouseOrderItem table for drag-and-drop ordering in UI (applicable to supplier orders)
-- Author: System
-- Date: 2025-10-27

-- Check if column doesn't exist before adding
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('WarehouseOrderItem') AND name = 'OrderIndex')
BEGIN
    ALTER TABLE [dbo].[WarehouseOrderItem] 
    ADD OrderIndex INT NULL;
    
    PRINT 'OrderIndex column added to WarehouseOrderItem table successfully.';
END
ELSE
BEGIN
    PRINT 'OrderIndex column already exists in WarehouseOrderItem table.';
END;

GO

-- Create index for better query performance when ordering by OrderIndex
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID('WarehouseOrderItem') AND name = 'IX_WarehouseOrderItem_OrderId_OrderIndex')
BEGIN
    CREATE INDEX IX_WarehouseOrderItem_OrderId_OrderIndex 
    ON [dbo].[WarehouseOrderItem](OrderId, OrderIndex);
    
    PRINT 'Index IX_WarehouseOrderItem_OrderId_OrderIndex created successfully.';
END
ELSE
BEGIN
    PRINT 'Index IX_WarehouseOrderItem_OrderId_OrderIndex already exists.';
END;

GO
