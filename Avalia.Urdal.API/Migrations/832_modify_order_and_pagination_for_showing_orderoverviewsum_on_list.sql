IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Order'
    AND COLUMN_NAME = 'OrderTotalExVat'
)
BEGIN
    ALTER TABLE [Order]
    ADD OrderTotalExVat decimal(18,2);
END

GO

IF NOT EXISTS (
	SELECT 1
	FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = 'Order'
	AND COLUMN_NAME = 'OrderTotalIncVat'
)
BEGIN
    ALTER TABLE [Order]
    ADD OrderTotalIncVat decimal(18,2);
END

GO

UPDATE dbo.[Order]
SET 
OrderTotalExVat = (ROUND((SELECT ISNULL(SUM(Sum_Ex_Vat), 0)
							FROM [OrderOverview]
							WHERE Order_Id = dbo.[Order].Id), 2)),
OrderTotalIncVat = (ROUND((SELECT ISNULL(SUM(Price), 0) 
							FROM [OrderOverview] 
							WHERE Order_Id = dbo.[Order].Id), 2))

GO