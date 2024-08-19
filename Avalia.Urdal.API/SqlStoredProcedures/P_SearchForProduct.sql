CREATE OR ALTER PROCEDURE [dbo].[P_SearchForProduct]
    -- Add the parameters for the stored procedure here
    @id int,
	@limit int,
    @excludeProductId int,
    @term varchar(255)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    WITH RankedSuppliers AS (
        SELECT
            ProductId,
            Id AS ProductSupplierId,
            AlternativeProductNumber_1,
            AlternativeProductNumber_2,
            ArticleNumber AS SupplierArticleNumber,
            ArticleName AS SupplierArticleName,
            IsMain,
            ROW_NUMBER() OVER(PARTITION BY ProductId ORDER BY IsMain DESC) AS Rank
        FROM ProductSupplier
    )
    SELECT top (@limit)
        Product.Id,
        Product.Number,
        Product.Name,
        Product.BatchRequired,
        Product.UnitId,
        P_Unit.Name AS UnitName,
        Product.IsActive,
        Product.CostPrice,
        Product.SalesPrice,
        Product.EarningGroupId,
        Product.OpenStructure,
        Product.Type,
        Product.Operation_Type,
        Product.Workflow_Id,
        Product.IsPackage,
        P_Workflow.Is_Generate_WIN as ProductWorkFlow_Is_Generate_Win,
        P_Workflow.States as Workflow_States,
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
        RS.IsMain
    FROM Product
    LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
    LEFT JOIN ProductWorkFlow AS P_Workflow ON Product.Workflow_Id = P_Workflow.Id
    LEFT JOIN RankedSuppliers RS ON Product.Id = RS.ProductId AND RS.Rank = 1
    WHERE Product.IsActive = 1 AND Product.Is_Rate = 0 AND (Product.NotASaleProduct is NULL OR Product.NotASaleProduct = 0)
        AND (@id = 0 OR Product.Id = @id)
        AND (@excludeProductId = 0 OR Product.Id != @excludeProductId)
        AND (Product.Number LIKE '%' + @term + '%'
            OR Product.Name LIKE '%' + @term + '%'
            OR Product.Barcode LIKE '%' + @term + '%'
            OR RS.SupplierArticleNumber LIKE '%' + @term + '%'
            OR RS.SupplierArticleName LIKE '%' + @term + '%'
            OR RS.AlternativeProductNumber_1 LIKE '%' + @term + '%'
            OR RS.AlternativeProductNumber_2 LIKE '%' + @term + '%')
    ORDER BY Product.Number, Product.Name


EXEC sp_recompile P_SearchForProduct

END