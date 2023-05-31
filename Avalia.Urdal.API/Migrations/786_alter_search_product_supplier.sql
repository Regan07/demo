ALTER PROCEDURE [dbo].[P_SearchProductWithSupplier]
	-- Add the parameters for the stored procedure here
	
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	WITH Records AS (
	Select [Product].Id
      ,[Product].Number
      ,[Product].Name,
	   [Product].Workflow_Id,
	   [Product].BatchRequired,
	   [Group_Id]
	  ,(Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc) as ProductSupplierId
	  From Product where Product.StockItem = 1
	)

	Select TOP(50)  
	Records.Id,
      Number,
      Records.Name,
	  Records.Workflow_Id,
	  Records.BatchRequired,
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  ProductWorkFlow.Is_Generate_WIN as ProductWorkflow_Is_Generate_Win,
	  ProductSupplier.ArticleNumber as SupplierArticleNumber,
	  ProductSupplier.ArticleName as SupplierArticleName,
	  ProductSupplier.IsMain,
	  Group_Id
	FROM Records
	LEFT JOIN ProductSupplier ON ProductSupplier.Id = Records.ProductSupplierId
	LEFT JOIN ProductWorkFlow ON ProductWorkFlow.Id = Records.Workflow_Id
	WHERE 
		(
		Number LIKE '%'+@search+'%'
		OR Records.Name LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleNumber LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleName LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@search+'%'
		)
END