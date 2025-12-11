-- Add rowVersion tracking fields to DuettConfiguration table for incremental syncing
-- These fields track the last synced rowVersion for each entity type in Duett API

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DuettConfiguration' AND COLUMN_NAME = 'CustomerLastRowVersion')
BEGIN
    ALTER TABLE DuettConfiguration ADD CustomerLastRowVersion BIGINT NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DuettConfiguration' AND COLUMN_NAME = 'SupplierLastRowVersion')
BEGIN
    ALTER TABLE DuettConfiguration ADD SupplierLastRowVersion BIGINT NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DuettConfiguration' AND COLUMN_NAME = 'ArticleLastRowVersion')
BEGIN
    ALTER TABLE DuettConfiguration ADD ArticleLastRowVersion BIGINT NULL;
END

GO
