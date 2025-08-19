-- Reconstruct OrderPaginationView table with all existing orders
-- This script clears the change log and populates the view with all orders

-- Clear existing change logs for order pagination
DELETE FROM ChangeLog WHERE Purpose = 'order_pagination';

-- Clear all records from OrderPaginationView
DELETE FROM OrderPaginationView;

-- Insert all orders into change log to trigger view population
INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose, ChangeTimestamp)
SELECT
    'Order' AS TableName,
    'I' AS OperationType,
    [Order].Id AS PrimaryKeyValue,
    0 AS Processed,
    'order_pagination' AS Purpose,
    GETDATE() AS ChangeTimestamp
FROM [Order];

-- Execute the update procedure to populate the view
EXEC P_UpdateOrderPaginationView;
