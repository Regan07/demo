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
