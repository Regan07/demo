ALTER PROCEDURE [dbo].[P_GetProductByOrdersWithQty]
	@order_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
	WarehouseOrderItem.OrderId as Id,
	Product.Id as ProductId,
	Product.Name AS ProductName, 
	Product.Number AS ProductNumber, 
	ProductUnit.Name as UnitName,
	WarehouseOrderItem.Id as ItemId,
	WarehouseOrderItem.Qty AS OrderedQty,
	WarehouseOrderItem.ReceivedQty  as ReceivedQty,
	-- (Select SUM (WarehouseReceivedOrder.ReceivedQty) FROM WarehouseReceivedOrder where WarehouseReceivedOrder.OrderItemId = WarehouseOrderItem.Id) as ReceivedQty,
	(Select SUM (WarehouseAdjustOrder.PickedQty) FROM WarehouseAdjustOrder where WarehouseAdjustOrder.OrderItemId = WarehouseOrderItem.Id) as PickedQty
	FROM WarehouseOrderItem
	LEFT JOIN Product On Product.Id = WarehouseOrderItem.ProductId
	LEFT JOIN ProductUnit ON ProductUnit.Id = Product.UnitId
	WHERE WarehouseOrderItem.OrderId = @order_id

EXEC sp_recompile P_GetProductByOrdersWithQty

END