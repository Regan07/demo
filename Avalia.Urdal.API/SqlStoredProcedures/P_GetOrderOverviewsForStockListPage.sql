CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderOverviewsForStockListPage]
	-- Add the parameters for the stored procedure here
	@productIds varchar(max),
	@warehouseIds varchar(max),
	@locationIds varchar(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	-- Modified to include PackedQty from PackingListItem to handle partially packed orders
	SELECT OrderOverview.Id,
	OrderOverview.Qty,
	OrderOverview.Order_Id,
	OrderOverview.Product_Id,
	OrderOverview.WarehouseId,
	OrderOverview.LocationId,
	OrderOverview.BatchNumber,
	ISNULL(SUM(PackingListItem.PackedQty), 0) AS PackedQty

	FROM OrderOverview 
	LEFT JOIN PackingListItem ON PackingListItem.OrderOverviewId = OrderOverview.Id
	WHERE		(
					(OrderOverview.Invoice_Id IS NULL OR OrderOverview.Invoice_Id = 0) OR
					(OrderOverview.Invoice_Id IS NOT NULL AND OrderOverview.Invoice_Id IN (Select Invoice.Id FROM Invoice where Invoice.Type = 1 -- 1 => invoice type
																														AND Invoice.Status = 'draft'))
				)
			AND (
					OrderOverview.Order_Id IN (Select [Order].Id FROM [Order] WHERE [Order].Status NOT IN (Select OrderStatusList.Id FROM OrderStatusList Where OrderStatusList.Release_Reserved_Stock = 1 OR OrderStatusList.IsClosed = 1))
				)
			AND (@productIds = '' OR OrderOverview.Product_Id IN (SELECT value FROM OPENJSON(@productIds)))
			AND ( OrderOverview.IsPackedAndStockAdjusted is null OR OrderOverview.IsPackedAndStockAdjusted = 0)
			AND ( OrderOverview.IsSupplierOrderCreatedByBackOrder is null OR OrderOverview.IsSupplierOrderCreatedByBackOrder = 0)
			AND ( OrderOverview.Is_Excluded_From_Invoice is null OR OrderOverview.Is_Excluded_From_Invoice = 0)
			AND ( OrderOverview.Is_Excluded is null OR OrderOverview.Is_Excluded = 0)
			AND (@warehouseIds = '' OR OrderOverview.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
			AND (@locationIds = '' OR OrderOverview.LocationId IN (SELECT value FROM OPENJSON(@locationIds)))
	GROUP BY 
		OrderOverview.Id,
		OrderOverview.Qty,
		OrderOverview.Order_Id,
		OrderOverview.Product_Id,
		OrderOverview.WarehouseId,
		OrderOverview.LocationId,
		OrderOverview.BatchNumber
END