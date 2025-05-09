DECLARE @BatchSize INT = 10000;
DECLARE @Offset INT = 0;
DECLARE @TotalCount INT = (SELECT COUNT(*) FROM Product);

WHILE @Offset < @TotalCount
BEGIN
    INSERT INTO ProductPaginationView 
    ([ProductId]
      ,[Number]
      ,[Name]
      ,[Type]
      ,[CostPrice]
      ,[SalesPrice]
      ,[Group_Id]
      ,[UnitId]
      ,[TypeId]
      ,[Supplier_Id]
      ,[Barcode]
      ,[IsActive]
      ,[VATId]
      ,[SalesAccountId]
      ,[GrosMargin]
      ,[PriceValidFrom]
      ,[IsPackage]
      ,[SalesPriceIncVat]
      ,[ProductGroupName]
      ,[ProductGroupNumber]
      ,[AlternativeProductNumber_1]
      ,[AlternativeProductNumber_2]
      ,[SupplierName]
      ,[SupplierArticleNumber]
      ,[SupplierPrice]
      ,[ProductSupplierId]
      ,[SalesAccountNumber]
      ,[SalesAccountName]
      ,[CostAccountId]
      ,[CostAccountNumber]
      ,[CostAccountName])
    SELECT 
            p.Id AS ProductId,
            p.Number,
            p.Name,
            p.Type,
            p.CostPrice,
            p.SalesPrice,
            p.Group_Id,
            p.UnitId,
            p.TypeId,
            p.Supplier_Id,
            p.Barcode,
            p.IsActive,
            p.VATId,
            p.SalesAccountId,
            p.GrosMargin,
            p.PriceValidFrom,
            p.IsPackage,
            p.SalesPriceIncVat,
            pg.Name AS ProductGroupName,
            pg.Number AS ProductGroupNumber,
            ps.AlternativeProductNumber_1,
            ps.AlternativeProductNumber_2,
            c.Name AS SupplierName,
            ps.ArticleNumber AS SupplierArticleNumber,
            ps.SupplierPrice,
            ps.Id AS ProductSupplierId,
            sa.AccountNumber AS SalesAccountNumber,
            sa.Name AS SalesAccountName,
            p.CostAccountId,
            ca.AccountNumber AS CostAccountNumber,
            ca.Name AS CostAccountName
    FROM Product p
    LEFT JOIN SalesAccount sa ON sa.Id = p.SalesAccountId
    LEFT JOIN CostAccount ca ON ca.Id = p.CostAccountId
    LEFT JOIN ProductGroup pg ON pg.Id = p.Group_Id AND pg.IsActive = 1
    LEFT JOIN ProductSupplier ps ON ps.Id = (
        SELECT TOP(1) ps_inner.Id 
        FROM ProductSupplier ps_inner 
        WHERE ps_inner.ProductId = p.Id 
        ORDER BY ps_inner.IsMain DESC
    )
    LEFT JOIN Customer c ON ps.SupplierId = c.Id
    ORDER BY p.Id
    OFFSET @Offset ROWS FETCH NEXT @BatchSize ROWS ONLY;

    SET @Offset = @Offset + @BatchSize;
END;
