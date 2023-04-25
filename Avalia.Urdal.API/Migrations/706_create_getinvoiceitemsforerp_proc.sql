CREATE PROCEDURE P_GetInvoiceItemsForERPSync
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
	InvoiceItem.Price,
	OrderOverview.SaleAccountId,
	SalesAccount.AccountNumber as SaleAccountNumber
	From InvoiceItem
	LEFT JOIN OrderOverview On OrderOverview.Invoice_Item_Id = InvoiceItem.Id
	LEFT JOIN SalesAccount ON SalesAccount.Id = OrderOverview.SaleAccountId
	where InvoiceItem.Invoice_Id = @invoice_id
END
GO