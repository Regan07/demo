ALTER PROCEDURE [dbo].[P_GetTransferOrdersForPWA]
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
		SRC_Warehouse.Name as SourceWarehouse, 
		DEST_Warehouse.Name as DestWarehouse,
		count(WO.Id) over() as Total
	From WarehouseOrder AS WO
	LEFT JOIN [dbo].[Warehouse] SRC_Warehouse ON SRC_Warehouse.Id = WO.WarehouseId
	LEFT JOIN [dbo].[Warehouse] DEST_Warehouse ON DEST_Warehouse.Id = WO.DestinationWarehouseId
	WHERE (WO.Type = 'transfer' AND WO.Status != 'draft' AND WO.Status != 'request' AND WO.Status != 'received') 
			AND (WO.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
			AND (WO.DestinationWarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
	ORDER BY WO.Number DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END
Go