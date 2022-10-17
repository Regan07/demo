ALTER PROCEDURE [dbo].[P_GetTransferOrdersCountForPWA]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT 
			WO.Id, WO.Number, WO.OrderDate, SRC_Warehouse.Name as SourceWarehouse, DEST_Warehouse.Name as DestWarehouse
		From WarehouseOrder AS WO
		LEFT JOIN [dbo].[Warehouse] SRC_Warehouse ON SRC_Warehouse.Id = WO.WarehouseId
		LEFT JOIN [dbo].[Warehouse] DEST_Warehouse ON DEST_Warehouse.Id = WO.DestinationWarehouseId
		WHERE (WO.Type = 'transfer' AND WO.Status != 'draft' AND WO.Status != 'request' AND WO.Status != 'received')
	)
	SELECT COUNT(*) AS Total FROM Records
END