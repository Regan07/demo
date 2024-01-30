ALTER PROCEDURE [dbo].[P_GetOrderOverview]
    -- Add the parameters for the stored procedure here
    @order_id int,
    @enabledColumns varchar(max),
	@exceludedfrominvoice int,
	@invoicedate_from varchar(50),
	@invoicedate_till varchar(50),
	@invoicedstatus int,
	@entry_type int,
	@productgroup_ids varchar(max),
	@zonevalues varchar(max),
	@hourfilleddate_applied int,
	@hourfilleddate_from varchar(50),
	@hourfilleddate_till varchar(50),
	@createddate_from varchar(50),
	@createddate_till varchar(50),
	@noZoneFilterApplied bit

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
    OrderOverview.WIN_Number,--last field in orderoverview,
	OrderOverview.ProductionProductId,
	OrderOverview.ProductionOrderId,
	OrderOverview.RelatedInvoice_OrderOverviewId,
	OrderOverview.Is_Locked,
	OrderOverview.VismaBusiness_Id,
	OrderOverview.KickBack,
	OrderOverview.PackageId,
	OrderOverview.MainPackageId,
	OrderOverview.PaddingIndex,
	OrderOverview.ZoneValue,
	OrderOverview.CostEarning_Percentage,
    Invoice.Number AS Invoiced,
    Invoice.Invoice_Date AS InvoiceDate,
    CreatedUser.Initial AS CreatedByInitial,
    CreatedUser.Name AS CreatedByName,
    ModifiedUser.Initial AS ModifiedByInitial,
    ModifiedUser.Name AS ModifiedByName,
    ProductUnit.Name UnitName,
    IIF(TripletexSupplierInvoice.InvoiceDate is null, null, CAST(TripletexSupplierInvoice.InvoiceDate as Date)) as SupplierInvoiceDate,
    ProductGroup.Name as ProductGroupName,
    Customer.Name AS SupplierName,
    Warehouse.Name AS WarehouseName,
    WarehouseLocation.Name AS WarehouseLocationName,
    Product.BatchRequired,
    Product.Equipment,
    Product.IsEquipmentCreated,
	CASE
        WHEN sc.HasProductionModule = 1 THEN ProductWorkFlow.Is_Generate_WIN
        ELSE 0
    END AS IsGenerateWIN,
    PackingListItem.PackingListId,
    PackingList.DateOn as PackedOn,
    CopiedOrder.Number as CopiedToOrderNumber,
    Expense.Title as ExpenseTitle,
    Expense.Sharepoint_Id as ExpenseSharePointId,
    -- ProductSupplier.ArticleNumber as SupplierArticleNumber,
    Product.Available as Product_OnStock,
	Product.AkontoValue as Product_Akonto,
    SalesAccount.AccountNumber as SaleAccountNumber,
    Product.StockItem as StockItem,
	Product.OpenStructure as IsOpenStructure,
	Product.CostPrice as ProductCostPrice,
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
    LEFT JOIN Warehouse ON Warehouse.Id = OrderOverview.WarehouseId
    LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = OrderOverview.LocationId
    LEFT JOIN PackingListItem ON PackingListItem.OrderOverviewId = OrderOverview.Id
    LEFT JOIN PackingList ON PackingList.Id = PackingListItem.PackingListId
    LEFT JOIN [Order] CopiedOrder ON CopiedOrder.Id = OrderOverview.CopiedToOrderId
    LEFT JOIN ProductGroup ON ProductGroup.Id  = OrderOverview.ProductGroupId AND ProductGroup.IsActive = 1
    LEFT JOIN TripletexSupplierInvoice ON TripletexSupplierInvoice.SupplierInvoiceId = OrderOverview.Supplier_InvoiceId
    LEFT JOIN Expense ON Expense.Id  = OrderOverview.ExpenseId
    -- LEFT JOIN ProductSupplier ON ProductSupplier.ProductId  = OrderOverview.Product_Id AND ProductSupplier.SupplierId  = OrderOverview.SupplierId
    LEFT JOIN SalesAccount ON SalesAccount.Id = OrderOverview.SaleAccountId
    LEFT JOIN ProductWorkFlow ON ProductWorkFlow.Id = Product.Workflow_Id
    LEFT JOIN SystemConfiguration AS sc ON 1 = 1
    WHERE 
	OrderOverview.Order_Id = @order_id
	AND (@invoicedstatus = 0 OR (@invoicedstatus = 1 AND Invoice.Number is not null) or ((@invoicedstatus = 2 AND Invoice.Number is null))) -- invoiced only, not inoviced only
	AND (@exceludedfrominvoice = 0 OR (@exceludedfrominvoice = 1 AND OrderOverview.Is_Excluded_From_Invoice = 1) or (@exceludedfrominvoice = 2 AND (OrderOverview.Is_Excluded_From_Invoice is null OR OrderOverview.Is_Excluded_From_Invoice = 0))) -- invoiced only, not inoviced only
	AND (@entry_type = 0 OR (@entry_type = 1 AND (OrderOverview.Entry_Type = 1 OR OrderOverview.Entry_Type = 0)) OR (@entry_type = 2 AND OrderOverview.Entry_Type = 2)) -- entry type filter
	AND (@productgroup_ids = '' OR (OrderOverview.ProductGroupId IN (SELECT value FROM OPENJSON(@productgroup_ids)))) -- product group filter
	AND (@zonevalues = '' 
			OR (@noZoneFilterApplied = 1 AND (OrderOverview.ZoneValue is null OR OrderOverview.ZoneValue = ''))
			OR (OrderOverview.ZoneValue IN (SELECT value FROM OPENJSON(@zonevalues)))) -- zone filter
	AND ((@invoicedate_from = '1753-01-01 00:00:00' AND @invoicedate_till = '9999-12-31 23:59:59') OR (Invoice.Invoice_Date >= CONVERT(DATETIME, @invoicedate_from, 102) AND Invoice.Invoice_Date <= CONVERT(DATETIME, @invoicedate_till, 102))) -- date filter
	AND ((@hourfilleddate_applied = 0) OR (@hourfilleddate_applied = 1 AND OrderOverview.Entry_Type = 2 AND (OrderOverview.Created_On >= CONVERT(DATETIME, @hourfilleddate_from, 102) AND OrderOverview.Created_On <= CONVERT(DATETIME, @hourfilleddate_till, 102))))
	AND (OrderOverview.Created_On >= CONVERT(DATETIME, @createddate_from, 102) AND OrderOverview.Created_On <= CONVERT(DATETIME, @createddate_till, 102))
	ORDER BY OrderOverview.Order_Index asc


EXEC sp_recompile P_GetOrderOverview
ENDALTER PROCEDURE [dbo].[P_GetOrderOverview]
    -- Add the parameters for the stored procedure here
    @order_id int,
    @enabledColumns varchar(max),
	@exceludedfrominvoice int,
	@invoicedate_from varchar(50),
	@invoicedate_till varchar(50),
	@invoicedstatus int,
	@entry_type int,
	@productgroup_ids varchar(max),
	@zonevalues varchar(max),
	@hourfilleddate_applied int,
	@hourfilleddate_from varchar(50),
	@hourfilleddate_till varchar(50),
	@createddate_from varchar(50),
	@createddate_till varchar(50),
	@noZoneFilterApplied bit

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
    OrderOverview.WIN_Number,--last field in orderoverview,
	OrderOverview.ProductionProductId,
	OrderOverview.ProductionOrderId,
	OrderOverview.RelatedInvoice_OrderOverviewId,
	OrderOverview.Is_Locked,
	OrderOverview.VismaBusiness_Id,
	OrderOverview.KickBack,
	OrderOverview.PackageId,
	OrderOverview.MainPackageId,
	OrderOverview.PaddingIndex,
	OrderOverview.ZoneValue,
	OrderOverview.CostEarning_Percentage,
    Invoice.Number AS Invoiced,
    Invoice.Invoice_Date AS InvoiceDate,
    CreatedUser.Initial AS CreatedByInitial,
    CreatedUser.Name AS CreatedByName,
    ModifiedUser.Initial AS ModifiedByInitial,
    ModifiedUser.Name AS ModifiedByName,
    ProductUnit.Name UnitName,
    IIF(TripletexSupplierInvoice.InvoiceDate is null, null, CAST(TripletexSupplierInvoice.InvoiceDate as Date)) as SupplierInvoiceDate,
    ProductGroup.Name as ProductGroupName,
    Customer.Name AS SupplierName,
    Warehouse.Name AS WarehouseName,
    WarehouseLocation.Name AS WarehouseLocationName,
    Product.BatchRequired,
    Product.Equipment,
    Product.IsEquipmentCreated,
	CASE
        WHEN sc.HasProductionModule = 1 THEN ProductWorkFlow.Is_Generate_WIN
        ELSE 0
    END AS IsGenerateWIN,
    PackingListItem.PackingListId,
    PackingList.DateOn as PackedOn,
    CopiedOrder.Number as CopiedToOrderNumber,
    Expense.Title as ExpenseTitle,
    Expense.Sharepoint_Id as ExpenseSharePointId,
    -- ProductSupplier.ArticleNumber as SupplierArticleNumber,
    Product.Available as Product_OnStock,
	Product.AkontoValue as Product_Akonto,
    SalesAccount.AccountNumber as SaleAccountNumber,
    Product.StockItem as StockItem,
	Product.OpenStructure as IsOpenStructure,
	Product.CostPrice as ProductCostPrice,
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
    LEFT JOIN Warehouse ON Warehouse.Id = OrderOverview.WarehouseId
    LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = OrderOverview.LocationId
    LEFT JOIN PackingListItem ON PackingListItem.OrderOverviewId = OrderOverview.Id
    LEFT JOIN PackingList ON PackingList.Id = PackingListItem.PackingListId
    LEFT JOIN [Order] CopiedOrder ON CopiedOrder.Id = OrderOverview.CopiedToOrderId
    LEFT JOIN ProductGroup ON ProductGroup.Id  = OrderOverview.ProductGroupId AND ProductGroup.IsActive = 1
    LEFT JOIN TripletexSupplierInvoice ON TripletexSupplierInvoice.SupplierInvoiceId = OrderOverview.Supplier_InvoiceId
    LEFT JOIN Expense ON Expense.Id  = OrderOverview.ExpenseId
    -- LEFT JOIN ProductSupplier ON ProductSupplier.ProductId  = OrderOverview.Product_Id AND ProductSupplier.SupplierId  = OrderOverview.SupplierId
    LEFT JOIN SalesAccount ON SalesAccount.Id = OrderOverview.SaleAccountId
    LEFT JOIN ProductWorkFlow ON ProductWorkFlow.Id = Product.Workflow_Id
    LEFT JOIN SystemConfiguration AS sc ON 1 = 1
    WHERE 
	OrderOverview.Order_Id = @order_id
	AND (@invoicedstatus = 0 OR (@invoicedstatus = 1 AND Invoice.Number is not null) or ((@invoicedstatus = 2 AND Invoice.Number is null))) -- invoiced only, not inoviced only
	AND (@exceludedfrominvoice = 0 OR (@exceludedfrominvoice = 1 AND OrderOverview.Is_Excluded_From_Invoice = 1) or (@exceludedfrominvoice = 2 AND (OrderOverview.Is_Excluded_From_Invoice is null OR OrderOverview.Is_Excluded_From_Invoice = 0))) -- invoiced only, not inoviced only
	AND (@entry_type = 0 OR (@entry_type = 1 AND (OrderOverview.Entry_Type = 1 OR OrderOverview.Entry_Type = 0)) OR (@entry_type = 2 AND OrderOverview.Entry_Type = 2)) -- entry type filter
	AND (@productgroup_ids = '' OR (OrderOverview.ProductGroupId IN (SELECT value FROM OPENJSON(@productgroup_ids)))) -- product group filter
	AND (@zonevalues = '' 
			OR (@noZoneFilterApplied = 1 AND (OrderOverview.ZoneValue is null OR OrderOverview.ZoneValue = ''))
			OR (OrderOverview.ZoneValue IN (SELECT value FROM OPENJSON(@zonevalues)))) -- zone filter
	AND ((@invoicedate_from = '1753-01-01 00:00:00' AND @invoicedate_till = '9999-12-31 23:59:59') OR (Invoice.Invoice_Date >= CONVERT(DATETIME, @invoicedate_from, 102) AND Invoice.Invoice_Date <= CONVERT(DATETIME, @invoicedate_till, 102))) -- date filter
	AND ((@hourfilleddate_applied = 0) OR (@hourfilleddate_applied = 1 AND OrderOverview.Entry_Type = 2 AND (OrderOverview.Created_On >= CONVERT(DATETIME, @hourfilleddate_from, 102) AND OrderOverview.Created_On <= CONVERT(DATETIME, @hourfilleddate_till, 102))))
	AND (OrderOverview.Created_On >= CONVERT(DATETIME, @createddate_from, 102) AND OrderOverview.Created_On <= CONVERT(DATETIME, @createddate_till, 102))
	ORDER BY OrderOverview.Order_Index asc


EXEC sp_recompile P_GetOrderOverview
END