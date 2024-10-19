CREATE OR ALTER PROCEDURE [dbo].[P_GetStocksPaginationTotalCount]
	@searchterm varchar(max),
	@warehouseIds varchar(max),
	@locationIds varchar(max),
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
				select * from (
						Select
								Product.Id as ProductId,
								Product.Number as ProductNumber,
								Product.Name as Description,
								Product.StockItem,
								ProductSupplier.ArticleNumber as SupplierArticleNumber,
								Supplier.Name as SupplierName,
								(Select 
											SUM(Stock.OnStock) 
										From 
											Stock 
										where 
											Stock.ProductId = Product.Id
											AND (@warehouseIds = '' OR Stock.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
									) as OnStock,
								(Select Count(Stock.Id) From Stock where Stock.ProductId = Product.Id) as StockRecordsCount
								from Product
								LEFT JOIN  [dbo].ProductSupplier 
									ON ProductSupplier.Id = (
											Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc)
									
								LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
								Where StockItem = 1
								AND (@productid = 0 or Product.Id = @productid) 
						)
						As ProductsWithStocks
						
					) As ProductsWithStocks_2
						Where 
						(
							(@warehouseIds = '' AND @locationIds = '' AND StockRecordsCount = 0) -- not exists in stock table, by default return this product
							OR 
							((@warehouseIds = '' OR (ProductId IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds))) AND OnStock > 0))
									AND (@locationIds = '' OR (ProductId IN (Select Stock.ProductId FROM Stock where Stock.LocationId IN (SELECT value FROM OPENJSON(@locationIds))) AND OnStock > 0)))
						)
						AND (ProductNumber LIKE '%'+@searchterm+'%'
								OR Description LIKE '%'+@searchterm+'%'
								OR SupplierArticleNumber LIKE '%'+@searchterm+'%'
								OR SupplierName LIKE '%'+@searchterm+'%'
							)

EXEC sp_recompile P_GetStocksPaginationTotalCount

END