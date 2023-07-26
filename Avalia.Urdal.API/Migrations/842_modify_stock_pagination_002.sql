ALTER PROCEDURE [dbo].[P_GetStocksPagination]
	@searchterm varchar(max),
	@warehouse int,
	@productid int,
	@offset int,
	@limit int,
	@sortcolumn NVARCHAR(MAX),
	@sortOrder NVARCHAR(MAX)
AS
BEGIN

	Declare @set_id as int;
	SET NOCOUNT ON;

	DECLARE @SqlQuery NVARCHAR(MAX)
	DECLARE @CountQuery NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

	SET @CommonSearchQuery_1 = N'Where  (@warehouse = 0 or Product.Id IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId = @warehouse) )
										AND (@productid = 0 or Product.Id = @productid) 
										AND Product.StockItem = 1
										AND (Product.Number LIKE ''%''+@searchterm+''%''
												OR Product.Name LIKE ''%''+@searchterm+''%''
												OR ProductSupplier.ArticleNumber LIKE ''%''+@searchterm+''%''
												OR Supplier.Name LIKE ''%''+@searchterm+''%''
											))'

	SET @SqlQuery = N'SELECT * FROM (select *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum  from (
							Select
									Product.Id as ProductId,
									Product.Number as ProductNumber,
									Product.Name as Description,
									Product.CostPrice,
									Product.SalesPrice as SalePrice,
									Product.BasePrice,
									Product.Available,
									ProductSupplier.ArticleNumber as SupplierArticleNumber,
									Supplier.Name as SupplierName,
									(Select SUM(Stock.OnStock) From Stock where Stock.ProductId = Product.Id) as OnStock,
									0 as Reserved,
									0 as OnOrder
									from Product
									LEFT JOIN  [dbo].ProductSupplier 
											ON ProductSupplier.Id = (
												Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
									
									LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
									' + @CommonSearchQuery_1 + '
						As ProductsWithStocks
			) AS ProductsWithStocks_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
			'
	 --QUERY TO GET TOTAL COUNT
    SET @CountQuery = N'select count(*) from (
							Select
									Product.Id as ProductId
									from Product
									LEFT JOIN  [dbo].ProductSupplier 
										ON ProductSupplier.Id = (
												Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
									
									LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
									' + @CommonSearchQuery_1 + '
						As ProductsWithStocks'

 

    -- SET @SqlQuery = @SqlQuery

	--QUERY TO GET TOTAL COUNT
	EXEC sp_executesql @SqlQuery, N'@offset int, @limit int, @searchterm NVARCHAR(255), @sortColumn NVARCHAR(50), @sortOrder NVARCHAR(4), @warehouse int, @productid int', 
									@offset, @limit, @searchterm, @sortColumn, @sortOrder, @warehouse, @productid

	EXEC sp_recompile P_GetStocksPagination

END
GO

CREATE OR ALTER PROCEDURE [dbo].[P_GetStocksPaginationTotalCount]
	@searchterm varchar(max),
	@warehouse int,
	@productid int,
	@offset int,
	@limit int,
	@sortcolumn NVARCHAR(MAX),
	@sortOrder NVARCHAR(MAX)
AS
BEGIN

	Declare @set_id as int;
	SET NOCOUNT ON;

	select count(*) from (
						Select
								Product.Id as ProductId
								from Product
								LEFT JOIN  [dbo].ProductSupplier 
									ON ProductSupplier.Id = (
											Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
									
								LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
								Where  (@warehouse = 0 or Product.Id IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId = @warehouse) )
									AND (@productid = 0 or Product.Id = @productid) 
									AND Product.StockItem = 1
									AND (Product.Number LIKE '%'+@searchterm+'%'
											OR Product.Name LIKE '%'+@searchterm+'%'
											OR ProductSupplier.ArticleNumber LIKE '%'+@searchterm+'%'
											OR Supplier.Name LIKE '%'+@searchterm+'%'
										))
						As ProductsWithStocks

EXEC sp_recompile P_GetStocksPaginationTotalCount

END