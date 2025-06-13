CREATE OR ALTER PROCEDURE [dbo].[P_GetCustomerOrderOverview]
    @customerid INT,
    @enabledColumns VARCHAR(MAX),
    @exceludedfrominvoice INT,
    @invoicedate_from VARCHAR(50),
    @invoicedate_till VARCHAR(50),
    @invoicedstatus INT,
    @entry_type INT,
    @productgroup_ids VARCHAR(MAX),
    @zonevalues VARCHAR(MAX),
    @hourfilleddate_applied INT,
    @hourfilleddate_from VARCHAR(50),
    @hourfilleddate_till VARCHAR(50),
    @createddate_from VARCHAR(50),
    @createddate_till VARCHAR(50),
    @noZoneFilterApplied BIT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        fo.*,
		fo.OrderCustomerId,
		fo.OrderName,
		fo.OrderName,
        Invoice.Number AS Invoiced,
        Invoice.Invoice_Date AS InvoiceDate,
        CreatedUser.Initial AS CreatedByInitial,
        CreatedUser.Name AS CreatedByName,
        ModifiedUser.Initial AS ModifiedByInitial,
        ModifiedUser.Name AS ModifiedByName,
        ProductUnit.Name AS UnitName,
        ProductUnit.Translations AS UnitTranslations,
        IIF(TripletexSupplierInvoice.InvoiceDate IS NULL, NULL, CAST(TripletexSupplierInvoice.InvoiceDate AS DATE)) AS SupplierInvoiceDate,
        ProductGroup.Name AS ProductGroupName,
        Customer.Name AS SupplierName,
        Warehouse.Name AS WarehouseName,
        WarehouseLocation.Name AS WarehouseLocationName,
        Product.BatchRequired,
        Product.Equipment,
        Product.IsEquipmentCreated,
        CASE WHEN sc.HasProductionModule = 1 THEN ProductWorkFlow.Is_Generate_WIN ELSE 0 END AS IsGenerateWIN,
        (
            SELECT 
                PackingList.Id AS PackingListId,
                PackingList.Number AS PackingListNumber,
                PackingList.DateOn AS PackedOn,
                PackingListItem.PackedQty AS PackedQty
            FROM PackingListItem
            LEFT JOIN PackingList ON PackingList.Id = PackingListItem.PackingListId
            WHERE PackingListItem.OrderOverviewId = fo.Id
            FOR JSON PATH
        ) AS PackingListData,
        CopiedOrder.Number AS CopiedToOrderNumber,
        Expense.Title AS ExpenseTitle,
        Expense.Sharepoint_Id AS ExpenseSharePointId,
        IIF(Stock.OnStock IS NOT NULL, Stock.OnStock, Product.Available) AS Product_OnStock,
        Product.AkontoValue AS Product_Akonto,
        SalesAccount.AccountNumber AS SaleAccountNumber,
        CostAccount.AccountNumber AS CostAccountNumber,
        Product.StockItem,
        Product.OpenStructure AS IsOpenStructure,
        Product.CostPrice AS ProductCostPrice,
        FieldOfExpertise.Name AS FieldOfExpertise_Name,
        CurrencyList.Name AS CurrencyName,
        0 AS Product_Reserved,
        0 AS Product_Available
    FROM (
        SELECT oo.*,
			o.CustomerId as OrderCustomerId,
			o.Number as OrderNumber,
			o.Name as OrderName
        FROM OrderOverview oo
        LEFT JOIN [Order] o ON o.Id = oo.Order_Id
        WHERE o.CustomerId = @customerid
          AND (
              @invoicedstatus = 0
              OR (@invoicedstatus = 1 AND oo.Invoice_Id IS NOT NULL)
              OR (@invoicedstatus = 2 AND oo.Invoice_Id IS NULL)
          )
          AND (
              @exceludedfrominvoice = 0
              OR (@exceludedfrominvoice = 1 AND oo.Is_Excluded_From_Invoice = 1)
              OR (@exceludedfrominvoice = 2 AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0))
          )
          AND (
              @entry_type = 0
              OR (@entry_type = 1 AND (oo.Entry_Type = 1 OR oo.Entry_Type = 0))
              OR (@entry_type = 2 AND oo.Entry_Type = 2)
          )
          AND (
              @productgroup_ids = ''
              OR (oo.ProductGroupId IN (SELECT value FROM OPENJSON(@productgroup_ids)))
          )
          AND (
              @zonevalues = ''
              OR (@noZoneFilterApplied = 1 AND (oo.ZoneValue IS NULL OR oo.ZoneValue = ''))
              OR (oo.ZoneValue IN (SELECT value FROM OPENJSON(@zonevalues)))
          )
          AND (
              (@invoicedate_from = '1753-01-01 00:00:00' AND @invoicedate_till = '9999-12-31 23:59:59')
              OR EXISTS (
                  SELECT 1 FROM Invoice inv 
                  WHERE inv.Id = oo.Invoice_Id 
                  AND inv.Invoice_Date BETWEEN TRY_CONVERT(DATETIME, @invoicedate_from, 102) AND TRY_CONVERT(DATETIME, @invoicedate_till, 102)
              )
          )
          AND (
              @hourfilleddate_applied = 0
              OR (@hourfilleddate_applied = 1 AND oo.Entry_Type = 2
                  AND oo.Created_On BETWEEN TRY_CONVERT(DATETIME, @hourfilleddate_from, 102) AND TRY_CONVERT(DATETIME, @hourfilleddate_till, 102))
          )
          AND (
              oo.Created_On BETWEEN TRY_CONVERT(DATETIME, @createddate_from, 102) AND TRY_CONVERT(DATETIME, @createddate_till, 102)
          )
    ) fo
    LEFT JOIN Invoice ON fo.Invoice_Id = Invoice.Id
    LEFT JOIN [User] CreatedUser ON CreatedUser.Id = fo.Created_By
    LEFT JOIN [User] ModifiedUser ON ModifiedUser.Id = fo.Modified_By
    LEFT JOIN ProductUnit ON fo.Unit_Id = ProductUnit.Id
    LEFT JOIN Customer ON Customer.Id = fo.SupplierId
    LEFT JOIN Product ON Product.Id = fo.Product_Id
    OUTER APPLY (
        SELECT SUM(s.OnStock) AS OnStock
        FROM Stock s
        WHERE s.ProductId = fo.Product_Id
          AND (fo.WarehouseId IS NULL OR fo.WarehouseId = s.WarehouseId)
    ) AS Stock
    LEFT JOIN Warehouse ON Warehouse.Id = fo.WarehouseId
    LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = fo.LocationId
    LEFT JOIN [Order] CopiedOrder ON CopiedOrder.Id = fo.CopiedToOrderId
    LEFT JOIN ProductGroup ON ProductGroup.Id = fo.ProductGroupId AND ProductGroup.IsActive = 1
    LEFT JOIN TripletexSupplierInvoice ON TripletexSupplierInvoice.SupplierInvoiceId = fo.Supplier_InvoiceId
    LEFT JOIN Expense ON Expense.Id = fo.ExpenseId
    LEFT JOIN SalesAccount ON SalesAccount.Id = fo.SaleAccountId
    LEFT JOIN CostAccount ON CostAccount.Id = fo.CostAccountId
    LEFT JOIN ProductWorkFlow ON ProductWorkFlow.Id = Product.Workflow_Id
    LEFT JOIN [Order] OriginalOrder ON OriginalOrder.Id = fo.Order_Id
    LEFT JOIN CurrencyList ON CurrencyList.Id = OriginalOrder.InvoiceCurrencyId
    LEFT JOIN FieldOfExpertise ON FieldOfExpertise.Id = fo.FieldOfExpertiseId
    LEFT JOIN SystemConfiguration AS sc ON 1 = 1
    ORDER BY fo.Order_Index ASC;

    EXEC sp_recompile 'P_GetCustomerOrderOverview';
END;
