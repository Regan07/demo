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
    SELECT * FROM (Select ROW_NUMBER() OVER (ORDER BY Product.Number, Product.Name) AS RowNum, [Product].Id,
        [Product].Number,
        [Product].Name,
        [Product].BatchRequired,
        [Product].UnitId,
        P_Unit.Name AS UnitName,
        [Product].IsActive,
        [Product].CostPrice,
        [Product].SalesPrice,
        [Product].EarningGroupId,
        [Product].OpenStructure,
        [Product].Type,
        [Product].Operation_Type,
        [Product].Workflow_Id,
		[Product].IsPackage,
		P_Workflow.Is_Generate_WIN as ProductWorkFlow_Is_Generate_Win,
        P_Workflow.States as Workflow_States,
        [Product].Group_Id,
        [Product].Equipment,
        [Product].SetNoDiscountAndEarning,
        [Product].StockItem,
      	ProductSupplier.Id as ProductSupplierId,
		ProductSupplier.AlternativeProductNumber_1,
     	ProductSupplier.AlternativeProductNumber_2,
     	ProductSupplier.ArticleNumber as SupplierArticleNumber,
     	ProductSupplier.ArticleName as SupplierArticleName,
     	ProductSupplier.IsMain
      From Product
     	LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
    	LEFT JOIN ProductWorkFlow AS P_Workflow ON Product.Workflow_Id = P_Workflow.Id
		LEFT JOIN ProductSupplier ON ProductSupplier.Id = (Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
      WHERE Product.IsActive = 1 AND Product.Is_Rate = 0
      AND (@id = 0 OR @id = Product.Id)
      AND (@excludeProductId = 0 OR @excludeProductId != Product.Id)
	  AND	(
       			Number LIKE '%'+@term+'%'
       			OR Product.Name LIKE '%'+@term+'%'
       			OR ProductSupplier.ArticleNumber LIKE '%'+@term+'%'
       			OR ProductSupplier.ArticleName LIKE '%'+@term+'%'
       			OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@term+'%'
       			OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@term+'%'
       			)
	) AS Records WHERE RowNum BETWEEN 0 AND 50

END

GO

ALTER PROCEDURE [dbo].[P_SearchProductWithSupplier]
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
	  where Product.StockItem = 1
	  AND 
	  (
		Product.Number LIKE '%'+@search+'%'
		OR Product.Name LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleNumber LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleName LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@search+'%'
		)
	) AS Records 
	WHERE RowNum BETWEEN 0 AND 50

		
END

GO