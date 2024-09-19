CREATE OR ALTER PROCEDURE [dbo].[P_GetPackageWinNumbersFromProduct]
	-- Add the parameters for the stored procedure here
	@package_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	WarehouseReceivedOrder.BatchNumber AS WIN_Number,
	Product.Id AS ProductId,
	Product.Number AS ProductNumber,
	Product.Name AS ProductName,
	CASE 
        WHEN (SELECT COUNT(*) FROM Warehouse) = 1 THEN (SELECT TOP 1 Name FROM Warehouse)
        ELSE Warehouse.Name
    END AS WarehouseName,
	WarehouseLocation.Name as LocationName
	FROM WarehouseReceivedOrder 
	LEFT JOIN Product ON WarehouseReceivedOrder.ProductId = Product.Id
	LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = WarehouseReceivedOrder.LocationId
	LEFT JOIN Warehouse ON Warehouse.Id = WarehouseReceivedOrder.WarehouseId
	WHERE 
	WarehouseReceivedOrder.BatchNumber is not null 
	AND
	(WarehouseReceivedOrder.ReceivedQty + WarehouseReceivedOrder.AdjustedQty) > 0
	AND
	WarehouseReceivedOrder.ProductId = (Select TOP(1) ProductPackage.ProductId 
											FROM ProductPackage 
											where ProductPackage.PackageId = @package_id 
													AND ProductPackage.IsCopyWin = 1
										)

EXEC sp_recompile P_GetPackageWinNumbersFromProduct

END