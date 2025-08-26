-- Clear existing change logs for customer pagination
DELETE FROM ChangeLog WHERE Purpose = 'customer_pagination';

-- Clear all records from CustomerPaginationView
IF OBJECT_ID('dbo.CustomerPaginationView', 'U') IS NOT NULL
BEGIN
    DELETE FROM CustomerPaginationView;
END

-- Insert all customers into change log to trigger view population
INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose, ChangeTimestamp)
SELECT
    'Customer' AS TableName,
    'U' AS OperationType,
    Customer.Id AS PrimaryKeyValue,
    0 AS Processed,
    'customer_pagination' AS Purpose,
    GETDATE() AS ChangeTimestamp
FROM Customer;

-- Execute the update procedure to populate the view
EXEC P_UpdateCustomerPaginationView;
