-- Migration to populate OrderIndex for existing WarehouseOrderItem records
-- This ensures all existing records have proper OrderIndex values based on their Id

-- Update OrderIndex for all warehouse order items grouped by OrderId
-- Items are ordered by their Id within each order
WITH OrderedItems AS (
    SELECT 
        Id,
        OrderId,
        ROW_NUMBER() OVER (PARTITION BY OrderId ORDER BY Id) AS NewOrderIndex
    FROM WarehouseOrderItem
    WHERE OrderIndex IS NULL OR OrderIndex = 0
)
UPDATE woi
SET woi.OrderIndex = oi.NewOrderIndex
FROM WarehouseOrderItem woi
INNER JOIN OrderedItems oi ON woi.Id = oi.Id;
