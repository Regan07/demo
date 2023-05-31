ALTER PROCEDURE [dbo].[P_GetOrderOverview]
    -- Add the parameters for the stored procedure here
    @order_id int,
    @enabledColumns varchar(max)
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
    OrderOverview.Order_Index,
    OrderOverview.Comments,
    OrderOverview.Is_Parent_Row,
    OrderOverview.Parent_Row,
    OrderOverview.Is_Akonto,
    OrderOverview.Entered_Qty,
    OrderOverview.Is_Hour_Or_UsedProduct,
    OrderOverview.Color,
    OrderOverview.Created_On,
    OrderOverview.Created_By,
    OrderOverview.Modified_On,
    OrderOverview.Modified_By,
    OrderOverview.Invoice_Item_Id,
    OrderOverview.Product_Id,
    OrderOverview.Is_Rate,
    OrderOverview.IsTaxRow,
    OrderOverview.RelatedTaxProductRowId,
    OrderOverview.Tripletex_Id,
    OrderOverview.Tripletex_Url,
    OrderOverview.Supplier_InvoiceId,
    OrderOverview.Supplier_InvoiceNumber,
    OrderOverview.Earning_Percentage,
    OrderOverview.Is_Excluded_From_Invoice,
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
    OrderOverview.IsPacked,
    OrderOverview.SupplierOrderItemIdRef,
    OrderOverview.CopiedToOrderId,
    OrderOverview.CopiedFromOrderOverviewId,
    OrderOverview.ProductGroupId,
    OrderOverview.InternalComments,
    OrderOverview.IsSentForPriceRequest,
    OrderOverview.ExpenseId as ExpenseId,
    OrderOverview.PcKasse_Id,
    OrderOverview.CheckListRowId,
    OrderOverview.CheckListFormId,
    OrderOverview.Cordel_Id,
    OrderOverview.EquipmentRentalId,
    OrderOverview.EquipmentRentalProductId,
    OrderOverview.ExpenseItemId,
    OrderOverview.SaleAccountId,
    OrderOverview.VatCode,
    OrderOverview.WIN_Number,--last field in orderoverview
    Invoice.Number AS Invoiced,
    CreatedUser.Initial AS CreatedByInitial,
    ModifiedUser.Initial AS ModifiedByInitial,
    ProductUnit.Name UnitName,
    IIF(TripletexSupplierInvoice.InvoiceDate is null, null, CAST(TripletexSupplierInvoice.InvoiceDate as Date)) as SupplierInvoiceDate,
    ProductGroup.Name as ProductGroupName,
    Customer.Name AS SupplierName,
    Warehouse.Name AS WarehouseName,
    WarehouseLocation.Name AS WarehouseLocationName,
    Product.BatchRequired,
	CASE
        WHEN sc.HasProductionModule = 1 THEN ProductWorkFlow.Is_Generate_WIN
        ELSE 0
    END AS IsGenerateWIN,
    PackingListItem.PackingListId,
    PackingList.DateOn as PackedOn,
    CopiedOrder.Number as CopiedToOrderNumber,
    Expense.Title as ExpenseTitle,
    Expense.Sharepoint_Id as ExpenseSharePointId,
    ProductSupplier.ArticleNumber as SupplierArticleNumber,
    Product.Available as Product_OnStock,
	Product.AkontoValue as Product_Akonto,
    SalesAccount.AccountNumber as SaleAccountNumber,
    Product.StockItem as StockItem,
    IIF('product_available' IN (SELECT value FROM OPENJSON(@enabledColumns)), 
                    (SELECT SUM(Qty) FROM OrderOverview AS SubQueryOrderOverview Where 
                                ((SubQueryOrderOverview.Invoice_Id is null OR SubQueryOrderOverview.Invoice_Id = 0) 
                                    OR (SubQueryOrderOverview.Invoice_Id is not null AND SubQueryOrderOverview.Invoice_Id IN (SELECT [Id] FROM Invoice where Invoice.Type = 1 and Invoice.Status = 'draft')))
                                AND SubQueryOrderOverview.Product_Id = OrderOverview.Product_Id), 0) AS Product_Reserved

 

    --IIF((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON('["product_onstock", "product_available"]') 
    --                            INTERSECT 
    --                            SELECT value FROM OPENJSON(@enabledColumns)) AS common_values) > 0, 
    --            (Select SUM(Stock.OnStock) From Stock where Stock.ProductId = Product.Id), 0) as Product_OnStock
    FROM OrderOverview 
    LEFT JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id
    LEFT JOIN [User] CreatedUser ON CreatedUser.Id = OrderOverview.Created_By
    LEFT JOIN [User] ModifiedUser ON ModifiedUser.Id = OrderOverview.Modified_By
    LEFT JOIN ProductUnit ON OrderOverview.Unit_Id = ProductUnit.Id
    LEFT JOIN Customer ON Customer.Id = OrderOverview.SupplierId
    LEFT JOIN Product ON Product.Id = OrderOverview.Product_Id
	LEFT JOIN ProductWorkFlow ON ProductWorkFlow.Id = Product.Workflow_Id
    LEFT JOIN Warehouse ON Warehouse.Id = OrderOverview.WarehouseId
    LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = OrderOverview.LocationId
    LEFT JOIN PackingListItem ON PackingListItem.OrderOverviewId = OrderOverview.Id
    LEFT JOIN PackingList ON PackingList.Id = PackingListItem.PackingListId
    LEFT JOIN [Order] CopiedOrder ON CopiedOrder.Id = OrderOverview.CopiedToOrderId
    LEFT JOIN ProductGroup ON ProductGroup.Id  = OrderOverview.ProductGroupId
    LEFT JOIN TripletexSupplierInvoice ON TripletexSupplierInvoice.InvoiceNumber = OrderOverview.Supplier_InvoiceNumber
    LEFT JOIN Expense ON Expense.Id  = OrderOverview.ExpenseId
    LEFT JOIN ProductSupplier ON ProductSupplier.ProductId  = OrderOverview.Product_Id AND ProductSupplier.SupplierId  = OrderOverview.SupplierId
    LEFT JOIN SalesAccount ON SalesAccount.Id = OrderOverview.SaleAccountId
	LEFT JOIN SystemConfiguration AS sc ON 1 = 1
    WHERE OrderOverview.Order_Id = @order_id ORDER BY OrderOverview.Order_Index asc

 


EXEC sp_recompile P_GetOrderOverview
END