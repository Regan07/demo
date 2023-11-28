ALTER TABLE SystemConfiguration
DROP CONSTRAINT DF_EnableProductStockItem;
GO

-- Then, alter the column to allow NULL and set the new default value
ALTER TABLE SystemConfiguration
ALTER COLUMN EnableProductStockItem bit NULL;
GO

-- Add a new default constraint with the default value of 0
ALTER TABLE SystemConfiguration
ADD CONSTRAINT DF_EnableProductStockItem DEFAULT(0) FOR EnableProductStockItem;
GO