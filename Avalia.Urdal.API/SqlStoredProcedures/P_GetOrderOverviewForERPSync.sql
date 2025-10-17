CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderOverviewForERPSync]
	-- Add the parameters for the stored procedure here
	@order_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	OO.Id,
	OO.Number,
	OO.Qty,
	OO.Base_Price,
	OO.Net_Price,
	OO.Price,
	OO.SaleAccountId,
	OO.Description,
	OO.Discount,
	OO.Vat,
	OO.Product_Id,
	OO.VatCode,
	OO.Cost,
	SalesAccount.AccountNumber as SaleAccountNumber,
	OO.CostAccountId,
	CostAccount.AccountNumber as CostAccountNumber,
	Product.CostAccount2Id,
	CostAccountForWarehouse.AccountNumber as WarehouseCostAccountNumber,
	OO.EquipmentIdForPO as EquipmentIdFromOrderLine,
	OO.DepartmentIdForPO as DepartmentIdFromOrderLine
	From OrderOverview OO
	LEFT JOIN SalesAccount ON SalesAccount.Id = OO.SaleAccountId
	LEFT JOIN CostAccount ON CostAccount.Id = OO.CostAccountId
	LEFT JOIN Product ON Product.Id = OO.Product_Id
	LEFT JOIN CostAccount CostAccountForWarehouse ON CostAccountForWarehouse.Id = Product.CostAccount2Id
	where OO.Order_Id = @order_id
END
