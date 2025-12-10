CREATE OR ALTER PROCEDURE [dbo].[P_GetSupplierProductAndPackages]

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
    ROUND(([ProductSupplier].RealCostNOK), 3) AS ProductCostPriceNOK,
	ProductWorkFlow.Is_Generate_WIN as ProductWorkflow_Is_Generate_Win,
    --ROUND(([ProductSupplier].Discounted / (Select IIF(UnitMatrix.Qty is null, 1, UnitMatrix.Qty) FROM UnitMatrix where UnitMatrix.Id = ProductSupplier.UnitId)), 2) AS Discounted,
	ROUND(([ProductSupplier].Discounted), 3) AS Discounted,
	ROUND(([ProductSupplier].RealCostNOK), 3) AS CostPriceNOK,
    [ProductSupplier].SupplierId,
	[ProductSupplier].ArticleNumber As SupplierArticleNumber,
    [ProductSupplier].AlternativeProductNumber_1 As Supplier_AlternativeProductNumber_1,
    [ProductSupplier].AlternativeProductNumber_2 As Supplier_AlternativeProductNumber_2,
    CurrencyList.Name AS CurrencyName,
	[ProductSupplier].CurrencyId as SupplierCurrencyId
    FROM [Product]
    LEFT JOIN ProductSupplier On Product.Id  = ProductSupplier.ProductId
	LEFT JOIN CurrencyList On ProductSupplier.CurrencyId = CurrencyList.Id
	LEFT JOIN ProductWorkFlow On Product.Workflow_Id = ProductWorkFlow.Id
	LEFT JOIN UnitMatrix ON UnitMatrix.Id = ProductSupplier.UnitId
	WHERE
	( 
		(
			Product.Id IN (Select ProductId from ProductSupplier where [ProductSupplier].SupplierId = @supplierid) 
			AND ( Product.IsPackage = 0 OR Product.IsPackage is null)
		)
		or Product.IsPackage = 1 
	)
    And (
        Product.Name LIKE '%'+@search_term+'%'  
        Or Product.Number LIKE '%'+@search_term+'%'
        Or [ProductSupplier].ArticleNumber LIKE '%'+@search_term+'%'
        Or [ProductSupplier].AlternativeProductNumber_1 LIKE '%'+@search_term+'%'
        Or [ProductSupplier].AlternativeProductNumber_2 LIKE '%'+@search_term+'%'
    )
	AND
	ProductSupplier.SupplierId = @supplierid AND ProductSupplier.Active = 1
	AND 
	Product.StockItem = 1 AND Product.IsActive = 1

    EXEC sp_recompile P_GetSupplierProductAndPackages

END