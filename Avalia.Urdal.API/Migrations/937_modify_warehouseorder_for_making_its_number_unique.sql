CREATE UNIQUE NONCLUSTERED INDEX idx_number_notnull
ON WarehouseOrder(Number)
WHERE Number IS NOT NULL;

GO