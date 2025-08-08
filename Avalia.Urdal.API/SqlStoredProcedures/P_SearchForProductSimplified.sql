CREATE OR ALTER PROCEDURE [dbo].[P_SearchForProductSimplified]
    @id INT,
    @orderId INT = NULL,
    @offerId INT = NULL,
    @limit INT,
    @excludeProductId INT,
    @term VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    -- Main query with the exchange rate applied
    ;WITH RankedSuppliers AS (
        SELECT
            ProductId,
            ProductSupplier.Id AS ProductSupplierId,
			ProductSupplier.SupplierId as ActualSupplierId,
            AlternativeProductNumber_1,
            AlternativeProductNumber_2,
            ArticleNumber AS SupplierArticleNumber,
            ArticleName AS SupplierArticleName,
            IsMain,
            ROW_NUMBER() OVER(PARTITION BY ProductId ORDER BY IsMain DESC) AS Rank
        FROM ProductSupplier
    )
    SELECT TOP (@limit)
        Product.Id,
        Product.Number,
        Product.Name,
        Product.BatchRequired,
        Product.UnitId,
        P_Unit.Name AS UnitName,
        Product.IsActive,
        Product.CostPrice,
        Product.EarningGroupId,
        Product.OpenStructure,
        Product.Type,
        Product.Operation_Type,
        Product.Workflow_Id,
        Product.IsPackage,
        Product.Group_Id,
        Product.Equipment,
        Product.SetNoDiscountAndEarning,
        Product.StockItem,
        Product.VATId,
        RS.ProductSupplierId,
        RS.AlternativeProductNumber_1,
        RS.AlternativeProductNumber_2,
        RS.SupplierArticleNumber,
        RS.SupplierArticleName,
        RS.IsMain,
		Supplier.Name as SupplierName
    FROM Product
    LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
    LEFT JOIN RankedSuppliers RS ON Product.Id = RS.ProductId AND RS.Rank = 1
	LEFT JOIN [Customer] Supplier ON Supplier.Id = RS.ActualSupplierId AND Supplier.IsSupplier = 1
    WHERE Product.IsActive = 1 
        AND Product.Is_Rate = 0 
        AND (@id = 0 OR Product.Id = @id)
        AND (@excludeProductId = 0 OR Product.Id != @excludeProductId)
        AND (Product.Number LIKE '%' + @term + '%'
            OR Product.Name LIKE '%' + @term + '%'
            OR Product.Barcode LIKE '%' + @term + '%'
            OR RS.SupplierArticleNumber LIKE '%' + @term + '%'
            OR RS.SupplierArticleName LIKE '%' + @term + '%'
            OR RS.AlternativeProductNumber_1 LIKE '%' + @term + '%'
            OR RS.AlternativeProductNumber_2 LIKE '%' + @term + '%')
    ORDER BY Product.Number, Product.Name;

    EXEC sp_recompile N'[dbo].[P_SearchForProductSimplified]';

END