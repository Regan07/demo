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
    ROUND(([ProductSupplier].Discounted / (Select IIF(UnitMatrix.Qty is null, 1, UnitMatrix.Qty) FROM UnitMatrix where UnitMatrix.Id = ProductSupplier.UnitId)), 2) AS Discounted,
    [ProductSupplier].SupplierId,
	[ProductSupplier].ArticleNumber As SupplierArticleNumber,
    CurrencyList.Name AS CurrencyName
    FROM [Product]
    LEFT JOIN ProductSupplier On Product.Id  = ProductSupplier.ProductId
	LEFT JOIN CurrencyList On ProductSupplier.CurrencyId = CurrencyList.Id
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