-- clear all the records from EquipmentPagiantionView

Delete from ChangeLog  WHERE Purpose = 'equipment_pagination';

Delete from EquipmentPaginationView;


-- insert all the equipments for view table
INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose, ChangeTimestamp)
SELECT
    'Equipment' AS TableName,
    'U' AS OperationType,
    Equipment.Id AS PrimaryKeyValue,
    0 AS Processed,
    'equipment_pagination' As Purpose,
    '2024-10-07 15:19:23.210'
FROM Equipment;
 
-- Execute the update procedure to populate the view
EXEC P_UpdateEquipmentPaginationView;



-- Reconstruct ProductPaginationView table with all existing products
-- This script clears the change log and populates the view with all products

-- Clear existing change logs for product pagination
DELETE FROM ChangeLog WHERE Purpose = 'product_pagination';

GO

-- Clear all records from ProductPaginationView
DELETE FROM ProductPaginationView;

-- Insert all products into change log to trigger view population
INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose, ChangeTimestamp)
SELECT
    'Product' AS TableName,
    'U' AS OperationType,
    Product.Id AS PrimaryKeyValue,
    0 AS Processed,
    'product_pagination' AS Purpose,
    GETDATE() AS ChangeTimestamp
FROM Product;

-- Execute the update procedure to populate the view
EXEC P_UpdateProductPaginationView;
