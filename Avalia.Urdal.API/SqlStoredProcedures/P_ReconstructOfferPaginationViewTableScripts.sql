-- Clear existing change logs for offer pagination
DELETE FROM ChangeLog WHERE Purpose = 'offer_pagination';

-- Clear all records from OfferPaginationView
DELETE FROM OfferPaginationView;

-- Insert all offers into change log to trigger view population
INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose, ChangeTimestamp)
SELECT
    'Offer' AS TableName,
    'U' AS OperationType,
    [Offer].Id AS PrimaryKeyValue,
    0 AS Processed,
    'offer_pagination' AS Purpose,
    GETDATE() AS ChangeTimestamp
FROM [Offer];

-- Execute the update procedure to populate the view
EXEC P_UpdateOfferPaginationView;