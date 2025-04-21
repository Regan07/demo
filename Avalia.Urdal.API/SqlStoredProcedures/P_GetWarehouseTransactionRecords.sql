CREATE OR ALTER PROCEDURE P_GetWarehouseTransactionRecords
    @fromDate DATE,
    @tillDate DATE,
    @productGroupIds VARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    WITH Records AS (
        SELECT 
            ISNULL(ProductStockHistory.ReceivedDate, ProductStockHistory.Date) AS [Date],
            ProductGroup.Id AS ProductGroupId,
            ProductGroup.Name AS ProductGroupName,
            ProductStockHistory.ProductId,
            Product.Number AS ProductNumber,
            Product.Name AS ProductDescription,
            ProductStockHistory.WarehouseId,
            Warehouse.Name AS WarehouseName,
            ProductStockHistory.Qty,
            ProductStockHistory.DiscountedNOK AS CostPrice,
            ProductStockHistory.OrderId,
            ProductStockHistory.[Type],
			IIF(ProductStockHistory.Type = 'warehouse', 
			(Select WarehouseOrder.Type FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
			, 'order') as WarehouseOrder_Type,

            -- Dynamic Order Number lookup based on type
            CASE 
                WHEN ProductStockHistory.Type = 'warehouse' THEN 
                    (SELECT WarehouseOrder.Number FROM WarehouseOrder WHERE WarehouseOrder.Id = ProductStockHistory.OrderId)
                WHEN ProductStockHistory.Type = 'production' THEN 
                    (SELECT ProductionOrder.Number FROM ProductionOrder WHERE ProductionOrder.Id = ProductStockHistory.OrderId)
                WHEN ProductStockHistory.Type = 'ccsheet' THEN 
                    (SELECT FORMAT([CCSheet].CreatedOn, 'dd.MM.yyyy') FROM [CCSheet] WHERE [CCSheet].Id = ProductStockHistory.OrderId)
                ELSE 
                    (SELECT CAST([Order].Number AS VARCHAR(50)) FROM [Order] WHERE [Order].Id = ProductStockHistory.OrderId)
            END AS OrderNumber

        FROM ProductStockHistory
        LEFT JOIN Warehouse ON Warehouse.Id = ProductStockHistory.WarehouseId
        LEFT JOIN Product ON Product.Id = ProductStockHistory.ProductId
        LEFT JOIN ProductGroup ON ProductGroup.Id = Product.Group_Id
        WHERE ProductId IS NOT NULL
    )

    SELECT * 
    FROM Records
    WHERE 
        [Date] >= @fromDate 
        AND [Date] < DATEADD(DAY, 1, @tillDate) -- inclusive tillDate
        AND (
            @productGroupIds IS NULL 
            OR @productGroupIds = '' 
            OR ProductGroupId IN (SELECT value FROM STRING_SPLIT(@productGroupIds, ','))
        )
    ORDER BY [Date] ASC;
END
