CREATE OR ALTER PROCEDURE [dbo].[P_SearchProductWithSupplier]
	-- Add the parameters for the stored procedure here
	
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	SELECT * FROM (
	Select ROW_NUMBER() OVER (ORDER BY Product.Number, Product.Name) AS RowNum, [Product].Id
      ,[Product].Number
      ,[Product].Name,
	  [Product].Barcode,
	   [Product].Workflow_Id,
	   [Product].BatchRequired,
	   [Group_Id]
	  ,ProductSupplier.Id as ProductSupplierId,
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  ProductWorkFlow.Is_Generate_WIN as ProductWorkflow_Is_Generate_Win,
	  ProductSupplier.ArticleNumber as SupplierArticleNumber,
	  ProductSupplier.ArticleName as SupplierArticleName,
	  ProductSupplier.IsMain
	  From Product 
		LEFT JOIN ProductSupplier ON ProductSupplier.Id = (Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
		LEFT JOIN ProductWorkFlow ON ProductWorkFlow.Id = [Product].Workflow_Id
	  where Product.StockItem = 1 AND Product.IsActive = 1
	  AND 
	  (
		Product.Number LIKE '%'+@search+'%'
		OR Product.Barcode LIKE '%'+@search+'%'
		OR Product.Name LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleNumber LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleName LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@search+'%'
		)
	) AS Records 
	WHERE RowNum BETWEEN 0 AND 50

		
END