CREATE OR ALTER PROCEDURE [dbo].[P_GetStocksPagination]
	@searchterm varchar(max),
	@warehouseIds varchar(max),
	@locationIds varchar(max),
	@productIds varchar(max),
	@offset int,
	@limit int,
	@sortcolumn NVARCHAR(MAX),
	@sortOrder NVARCHAR(MAX),
	@exclusiveSearch bit,
	@groupId int,
	@supplierId int
AS
BEGIN

	Declare @set_id as int;
	SET NOCOUNT ON;

	DECLARE @SqlQuery NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

	SET @CommonSearchQuery_1 = N'Where (
											(@warehouseIds = '''' OR (ProductId IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))))
											AND (@locationIds = '''' OR (ProductId IN (Select Stock.ProductId FROM Stock where Stock.LocationId IN (SELECT value FROM OPENJSON(@locationIds)))))
									   )
										
										AND (ProductNumber LIKE ''%''+@searchterm+''%''
												OR Description LIKE ''%''+@searchterm+''%''
												OR SupplierArticleNumber LIKE ''%''+@searchterm+''%''
												OR SupplierName LIKE ''%''+@searchterm+''%''
											)
										'

	SET @CommonSearchQuery_2 = N'Where (
									   (StockRecordsCount = 0) -- not exists in stock table, by default return this product
									   OR 
										(
											(@warehouseIds = '''' OR (ProductId IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))))
											AND (@locationIds = '''' OR (ProductId IN (Select Stock.ProductId FROM Stock where Stock.LocationId IN (SELECT value FROM OPENJSON(@locationIds)))))
										)
									   )
										
										AND (ProductNumber LIKE ''%''+@searchterm+''%''
												OR Description LIKE ''%''+@searchterm+''%''
												OR SupplierArticleNumber LIKE ''%''+@searchterm+''%''
												OR SupplierName LIKE ''%''+@searchterm+''%''
											)
										'


	SET @SqlQuery = N'Select* from
				(SELECT *
					FROM (select *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum  from (
							Select
									Product.Id as ProductId,
									Product.Number as ProductNumber,
									Product.Name as Description,
									Product.CostPrice,
									Product.SalesPrice as SalePrice,
									Product.StockItem,
									Product.BasePrice,
									Product.Available,
									ProductSupplier.ArticleNumber as SupplierArticleNumber,
									Supplier.Name as SupplierName,
									ProductUnit.Name as SaleUnitName,
									0 as Reserved,
									0 as OnOrder,
									ISNULL((Select 
											SUM(Stock.OnStock) 
										From 
											Stock 
										where 
											Stock.ProductId = Product.Id
											AND (@warehouseIds = '''' OR Stock.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
											AND (@locationIds = '''' OR Stock.LocationId IN (SELECT value FROM OPENJSON(@locationIds)))
									), 0) as OnStock,
									(Select Count(Stock.Id) From Stock where Stock.ProductId = Product.Id) as StockRecordsCount
									from Product
									LEFT JOIN  [dbo].ProductSupplier 
											ON ProductSupplier.Id = (
												Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
									
									LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
									LEFT JOIN ProductUnit ON ProductUnit.Id = ((Select TOP(1) UnitMatrix.UnitId FROM UnitMatrix WHERE UnitMatrix.ProductId = Product.Id AND UnitMatrix.IsSaleUnit = 1))
									Where StockItem = 1
									AND (@productIds = '''' OR (Product.Id IN (SELECT value FROM OPENJSON(@productIds))))
									AND (@groupId = 0 OR (@groupId = Product.Group_Id))
									AND (@supplierId = 0 OR (@supplierId = Supplier.Id))
						)
						As ProductsWithStocks
			' + IIF((@exclusiveSearch = 1 AND @warehouseIds != '') OR @locationIds != '', @CommonSearchQuery_1, @CommonSearchQuery_2) + '
			) 
			AS ProductsWithStocks_2
			) 
			
			AS ProductsWithStocks_3
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
			'
	
    -- SET @SqlQuery = @SqlQuery

	--QUERY TO GET TOTAL COUNT
	EXEC sp_executesql @SqlQuery, N'@offset int, @limit int, @searchterm NVARCHAR(255), @sortColumn NVARCHAR(50), @sortOrder NVARCHAR(4), @warehouseIds varchar(max),
									@locationIds varchar(max), @exclusiveSearch bit, @groupId int, @supplierId int, @productIds varchar(max)', 
									@offset, @limit, @searchterm, @sortColumn, @sortOrder, @warehouseIds, @locationIds, @exclusiveSearch, @groupId, @supplierId, @productIds

	EXEC sp_recompile P_GetStocksPagination

END