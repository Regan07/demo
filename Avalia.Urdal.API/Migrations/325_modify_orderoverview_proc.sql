ALTER PROCEDURE [dbo].[P_GetOrderOverview]
	-- Add the parameters for the stored procedure here
	@order_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	OrderOverview.Id,
	OrderOverview.Order_Id,
	OrderOverview.Entry_Type,
	OrderOverview.Entry_Id,
	OrderOverview.Number,
	OrderOverview.Description,
	OrderOverview.Qty,
	OrderOverview.To_Invoice,
	OrderOverview.Net_Price,
	OrderOverview.Base_Price,
	OrderOverview.Unit_Id,
	OrderOverview.Discount,
	OrderOverview.Vat,
	OrderOverview.Sum_Ex_Vat,
	OrderOverview.Price,
	OrderOverview.Cost,
	OrderOverview.DB,
	OrderOverview.DG,
	OrderOverview.Invoice_Id,
	OrderOverview.Is_Excluded,
	OrderOverview.Is_Excluded_From_Invoice,
	OrderOverview.Order_Index,
	OrderOverview.Comments,
	OrderOverview.Is_Parent_Row,
	OrderOverview.Parent_Row,
	OrderOverview.Is_Akonto,
	OrderOverview.Entered_Qty,
	OrderOverview.Is_Hour_Or_UsedProduct,
	OrderOverview.Color,
	Invoice.Number AS Invoiced,
	OrderOverview.Created_By,
	OrderOverview.Created_On,
	OrderOverview.Modified_By,
	OrderOverview.Modified_On,
	OrderOverview.Invoice_Item_Id,
	OrderOverview.Product_Id,
	OrderOverview.Is_Rate,
	OrderOverview.IsTaxRow,
	OrderOverview.Earning_Percentage,
	OrderOverview.Supplier_InvoiceId,
	OrderOverview.Supplier_InvoiceNumber,
	OrderOverview.RelatedTaxProductRowId,
	CreatedUser.Initial AS CreatedByInitial,
	ModifiedUser.Initial AS ModifiedByInitial,
	ProductUnit.Name UnitName,
	OrderOverview.StockAdjusted,
	OrderOverview.IsFreight,
	OrderOverview.WarehouseId,
	OrderOverview.LocationId,
	OrderOverview.BatchNumber,
	OrderOverview.SupplierId,
	OrderOverview.IsPackage,
	OrderOverview.QtyAdjusted,
	OrderOverview.OriginalQty,
	OrderOverview.SupplierOrderId,
	OrderOverview.SupplierOrderItemId,
	Customer.Name AS SupplierName,
	Product.BatchRequired
	FROM OrderOverview 
	LEFT JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id
	LEFT JOIN [User] CreatedUser ON CreatedUser.Id = OrderOverview.Created_By
	LEFT JOIN [User] ModifiedUser ON ModifiedUser.Id = OrderOverview.Modified_By
	LEFT JOIN ProductUnit ON OrderOverview.Unit_Id = ProductUnit.Id
	LEFT JOIN Customer ON Customer.Id = OrderOverview.SupplierId
	LEFT JOIN Product ON Product.Id = OrderOverview.Product_Id
	WHERE OrderOverview.Order_Id = @order_id ORDER BY OrderOverview.Order_Index ASC
END

GO

Alter PROCEDURE [dbo].[P_SearchForProductBySupplier]
	-- Add the parameters for the stored procedure here
	@supplierId int,
	@term varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT TOP(50) Product.Id,
	Number,
	Product.Name,
	UnitId,
	P_Unit.Name AS UnitName,
	Product.IsActive,
	Product.CostPrice,
	Product.SalesPrice,
	Product.OpenStructure,
	Product.Type,
	Product.BatchRequired
	From [dbo].Product
	LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
	WHERE Product.Id IN (Select ProductSupplier.ProductId FROm ProductSupplier WHERE ProductSupplier.SupplierId = @supplierId) 
	AND Product.IsActive = 1 AND Product.Is_Rate = 0
	AND
	(
		Product.Number LIKE '%'+@term+'%'
		OR CONCAT(Product.Number, ' ', Product.Name) LIKE '%'+@term+'%'
		OR Product.Name LIKE '%'+@term+'%'
	)
	ORDER BY Product.Number
END