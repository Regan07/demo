CREATE OR ALTER PROCEDURE [dbo].[P_GetInvoiceItemsForERPSync]
	-- Add the parameters for the stored procedure here
	@invoice_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	InvoiceItem.Id,
	InvoiceItem.Qty,
	InvoiceItem.Base_Price,
	InvoiceItem.Net_Price,
	InvoiceItem.Price,
	InvoiceItem.SaleAccountId,
	InvoiceItem.Description,
	InvoiceItem.Discount,
	InvoiceItem.Vat,
	InvoiceItem.Product_Id,
	InvoiceItem.VatCode,
	InvoiceItem.Cost,
	SalesAccount.AccountNumber as SaleAccountNumber,
	InvoiceItem.CostAccountId,
	CostAccount.AccountNumber as CostAccountNumber,
	Product.CostAccount2Id,
	CostAccountForWarehouse.AccountNumber as WarehouseCostAccountNumber,
	OO.EquipmentIdForPO as EquipmentIdFromOrderLine,
	OO.DepartmentIdForPO as DepartmentIdFromOrderLine,
	InvoiceItem.IsInformation
	From InvoiceItem
	LEFT JOIN SalesAccount ON SalesAccount.Id = InvoiceItem.SaleAccountId
	LEFT JOIN CostAccount ON CostAccount.Id = InvoiceItem.CostAccountId
	LEFT JOIN Product ON Product.Id = InvoiceItem.Product_Id
	LEFT JOIN CostAccount CostAccountForWarehouse ON CostAccountForWarehouse.Id = Product.CostAccount2Id
	LEFT JOIN OrderOverview OO ON OO.Invoice_Item_Id = InvoiceItem.Id
	where InvoiceItem.Invoice_Id = @invoice_id AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)
END