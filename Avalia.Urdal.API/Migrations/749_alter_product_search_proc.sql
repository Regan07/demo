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
	   [Product].Workflow_Id
	  ,[Group_Id]
	  ,(Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc) as ProductSupplierId
	  From Product where Product.StockItem = 1
	)

	Select TOP(50)  
	Records.Id,
      Number,
      Records.Name,
	  Records.Workflow_Id,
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

GO

ALTER PROCEDURE [dbo].[P_GetSupplierProductAndPackages]

    -- Add the parameters for the stored procedure here

    @supplierid varchar(25),
    @search_term varchar(25)

AS

BEGIN

    -- SET NOCOUNT ON added to prevent extra result sets from

    -- interfering with SELECT statements.

    SET NOCOUNT ON;


    SELECT TOP(50)
    Product.Id as ProductId,
    Product.Number as ProductNumber,
    Product.Name as ProductName,
    Product.IsPackage,
    Product.MinStock,
    Product.Available,
    Product.BatchRequired,
	Product.CostPrice AS CostPriceNOK,
	ProductWorkFlow.Is_Generate_WIN as ProductWorkflow_Is_Generate_Win,
    ROUND(([ProductSupplier].Discounted / (Select IIF(UnitMatrix.Qty is null, 1, UnitMatrix.Qty) FROM UnitMatrix where UnitMatrix.Id = ProductSupplier.UnitId)), 2) AS Discounted,
    [ProductSupplier].SupplierId,
	[ProductSupplier].ArticleNumber As SupplierArticleNumber,
    CurrencyList.Name AS CurrencyName
    FROM [Product]
    LEFT JOIN ProductSupplier On Product.Id  = ProductSupplier.ProductId
	LEFT JOIN CurrencyList On ProductSupplier.CurrencyId = CurrencyList.Id
	LEFT JOIN ProductWorkFlow On Product.Workflow_Id = ProductWorkFlow.Id
	WHERE
	( 
		(
			Product.Id IN (Select ProductId from ProductSupplier where [ProductSupplier].SupplierId = @supplierid) 
			AND ( Product.IsPackage = 0 OR Product.IsPackage is null)
		)
		or Product.IsPackage = 1 
	)
    And (
        Product.Name LIKE '%'+@search_term+'%'  Or Product.Number LIKE '%'+@search_term+'%'
    )
	AND
	ProductSupplier.SupplierId = @supplierid
	AND 
	Product.StockItem = 1

END