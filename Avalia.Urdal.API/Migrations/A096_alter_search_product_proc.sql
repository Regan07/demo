ALTER PROCEDURE [dbo].[P_SearchForProduct]
    -- Add the parameters for the stored procedure here
    @id int,
    @excludeProductId int,
    @term varchar(255)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    SELECT 
		TOP(50)
		ProductWithMainSupplier.*,
		ProductUnit.Name AS UnitName,
		ProductWorkFlow.Is_Generate_WIN as ProductWorkFlow_Is_Generate_Win,
		ProductWorkFlow.States as Workflow_States
		FROM (
			SELECT 
				
				[Product].Id,
       			[Product].Number,
       			[Product].Name,
       			[Product].BatchRequired,
       			[Product].UnitId,
       			[Product].IsActive,
       			[Product].CostPrice,
       			[Product].SalesPrice,
       			[Product].EarningGroupId,
       			[Product].OpenStructure,
       			[Product].Type,
       			[Product].Operation_Type,
       			[Product].Workflow_Id,
				[Product].IsPackage,
       			[Product].Group_Id,
       			[Product].Equipment,
       			[Product].SetNoDiscountAndEarning,
       			[Product].StockItem,
		
				ProductSupplier.Id as ProductSupplierId,
				ProductSupplier.AlternativeProductNumber_1,
     			ProductSupplier.AlternativeProductNumber_2,
     			ProductSupplier.ArticleNumber as SupplierArticleNumber,
     			ProductSupplier.ArticleName as SupplierArticleName,
     			ProductSupplier.IsMain,
				ROW_NUMBER() OVER (PARTITION BY ProductSupplier.ProductId ORDER BY ProductSupplier.IsMain DESC) AS RowNum
			FROM
				Product
				LEFT JOIN ProductSupplier ON ProductSupplier.ProductId = Product.Id
		
				WHERE Product.IsActive = 1 AND Product.Is_Rate = 0
     			  AND (@id = 0 OR @id = Product.Id)
     			  AND (@excludeProductId = 0 OR @excludeProductId != Product.Id)
				 AND  (
       				Product.Number LIKE '%'+@term+'%'
       				OR Product.Name LIKE '%'+@term+'%'
       				OR Product.Barcode LIKE '%'+@term+'%'
       				OR ProductSupplier.ArticleNumber LIKE '%'+@term+'%'
       				OR ProductSupplier.ArticleName LIKE '%'+@term+'%'
       				OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@term+'%'
       				OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@term+'%'
      			)
		) AS ProductWithMainSupplier
		LEFT JOIN ProductUnit ON UnitId = ProductUnit.Id
		LEFT JOIN ProductWorkFlow ON Workflow_Id = ProductWorkFlow.Id
		WHERE RowNum = 1
		Order by ProductWithMainSupplier.Number, ProductWithMainSupplier.[Name]


EXEC sp_recompile P_SearchForProduct

END