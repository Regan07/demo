ALTER PROCEDURE [dbo].[P_GetAdjustmentOrdersForPWA]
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
		WO.OrderDate,
		WO.Status,
		Warehouse.Name as WarehouseName,
		(SELECT SUM(WarehouseOrderItem.Qty) FROM WarehouseOrderItem WHERE WarehouseOrderItem.OrderId = WO.Id) AS Qty,
		count(WO.Id) over() as Total
	From WarehouseOrder AS WO
	LEFT JOIN Warehouse On Warehouse.Id = WO.WarehouseId
	WHERE (WO.Type = 'adjustment' AND WO.Status != 'received')
		AND (WO.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
	ORDER BY WO.Number DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END
Go