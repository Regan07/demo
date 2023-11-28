DECLARE @constraintName NVARCHAR(200);

SELECT TOP(1) @constraintName = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON dc.parent_column_id = c.column_id
WHERE c.object_id = OBJECT_ID('SystemConfiguration')
AND c.name = 'EnableProductStockItem';

DECLARE @sql NVARCHAR(MAX);
SET @sql = 'ALTER TABLE SystemConfiguration DROP CONSTRAINT ' + QUOTENAME(@constraintName);
EXEC sp_executesql @sql;
GO

ALTER TABLE SystemConfiguration
ALTER COLUMN EnableProductStockItem bit NULl;
GO