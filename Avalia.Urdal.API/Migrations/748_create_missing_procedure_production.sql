CREATE PROCEDURE [dbo].[P_GetRawMaterialStocksWithWarehouseAndLocation]
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	Stock.Id,
	Stock.LocationId,
	Stock.OnStock,
	Stock.ProductId,
	Stock.WarehouseId,
	Warehouse.Name as Warehouse_Name,
	WarehouseLocation.Name as WarehouseLocation_Name,
	WarehouseLocation.Id as WarehouseLocation_Id,
	WarehouseReceivedOrder.BatchNumber
	FROM Stock
	LEFT JOIN Warehouse ON Stock.WarehouseId = Warehouse.Id
	LEFT JOIN WarehouseLocation ON Stock.LocationId = WarehouseLocation.Id
	LEFT JOIN WarehouseReceivedOrder ON WarehouseReceivedOrder.ProductId = Stock.ProductId
		and WarehouseReceivedOrder.WarehouseId = Stock.WarehouseId and WarehouseReceivedOrder.LocationId = Stock.LocationId
		and (WarehouseReceivedOrder.ReceivedQty + WarehouseReceivedOrder.AdjustedQty) > 0
	WHERE Stock.WarehouseId != 0 AND Stock.LocationId != 0
END
GO