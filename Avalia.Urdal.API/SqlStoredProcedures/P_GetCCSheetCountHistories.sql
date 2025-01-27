CREATE OR ALTER PROCEDURE P_GetCCSheetCountHistories
	-- Add the parameters for the stored procedure here
	@productId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
		CCSheetCountHistory.ProductId,
		CCSheetCountHistory.OnStock,
		CCSheetCountHistory.Counted,
		CCSheetCountHistory.CountedOn,
		CCSheetCountHistory.BatchNumber,
		[User].Name as CountedByName,
		Warehouse.Name as WarehouseName,
		WarehouseLocation.Name as LocationName
	from CCSheetCountHistory 
	LEFT JOIN CCSheet On CCSheet.Id = CCSheetCountHistory.CCSheetId
	LEFT JOIN Warehouse On Warehouse.Id = CCSheet.WarehouseId
	LEFT JOIN WarehouseLocation On WarehouseLocation.Id = CCSheetCountHistory.LocationId
	LEFT JOIN [User] on [User].Id = CCSheetCountHistory.CountedBy
	WHERE CCSheetCountHistory.ProductId = @productId
END
