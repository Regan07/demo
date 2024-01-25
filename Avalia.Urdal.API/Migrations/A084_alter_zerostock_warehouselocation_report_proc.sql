ALTER   PROCEDURE [dbo].[P_GetLocationsWithNoStockForReport]
    -- Add the parameters for the stored procedure here
    @warehouseIds varchar(max)

AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
    WarehouseLocation.Id as LocationId,
    WarehouseLocation.Name as LocationName,
    Warehouse.Name as WarehosueName,
	WarehouseLocation.WarehouseId as WarehouseId
    From
    WarehouseLocation
    LEFT JOIN Warehouse ON WarehouseLocation.WarehouseId = Warehouse.Id
    WHERE
    (@warehouseIds = ''   OR (WarehouseLocation.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds))))
	AND  WarehouseLocation.Id NOT IN (SELECT LocationId FROM Stock WHERE OnStock != 0)
	AND Warehouse.IsActive = 1
	AND WarehouseLocation.IsActive = 1

	EXEC sp_recompile P_GetLocationsWithNoStockForReport


END