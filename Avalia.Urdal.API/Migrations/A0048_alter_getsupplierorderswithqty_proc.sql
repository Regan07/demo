ALTER PROCEDURE [dbo].[P_GetSupplierOrdersWithQty]
	@offset int,
	@limit int,
	@warehouseIds varchar(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		WO.Id, 
		WO.Number, 
		WO.SupplierId, 
		Customer.Name as SupplierName, 
		WO.OrderDate,
		WO.Status,
		(SELECT SUM(WarehouseReceivedOrder.ReceivedQty) FROM WarehouseReceivedOrder WHERE WarehouseReceivedOrder.OrderItemId IN 
		(SELECT WarehouseOrderItem.Id FROM WarehouseOrderItem WHERE WarehouseOrderItem.OrderId = WO.Id)
		) AS ReceivedQty,
		count(WO.Id) over() as Total
	From WarehouseOrder AS WO
	LEFT JOIN [dbo].[Customer] Customer ON Customer.Id = WO.SupplierId
	WHERE (WO.Type = 'supplier' AND WO.Status != 'draft' AND WO.Status != 'received')
		AND (WO.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
	ORDER BY WO.Number DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END
Go