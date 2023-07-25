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

	SET @CommonSearchQuery_1 = N'Where  
										(@warehouse = 0 or Product.Id IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId = @warehouse) )
										AND ( @productid = 0 or Product.Id = @productid) 
										AND Product.StockItem = 1) '

	SET @CommonSearchQuery_2 = N'Where
							(
							ProductNumber LIKE ''%''+@searchterm+''%''
							OR Description LIKE ''%''+@searchterm+''%''
							OR SupplierArticleNumber LIKE ''%''+@searchterm+''%''
							OR SalePrice LIKE ''%''+@searchterm+''%''
							OR OnStock LIKE ''%''+@searchterm+''%''
							OR CostPrice LIKE ''%''+@searchterm+''%''
							OR Available LIKE ''%''+@searchterm+''%''
							OR Reserved LIKE ''%''+@searchterm+''%''
							OR OnOrder LIKE ''%''+@searchterm+''%''
							OR BatchNumbers LIKE ''%''+@searchterm+''%''
							OR WarehouseNames LIKE ''%''+@searchterm+''%''
							OR LocationNames LIKE ''%''+@searchterm+''%''
							OR SupplierName LIKE ''%''+@searchterm+''%''
							)'

	SET @SqlQuery = N'SELECT * FROM (select *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum  from (
							Select
									Product.Id as ProductId,
									Product.Number as ProductNumber,
									Product.Name as Description,
									Product.CostPrice,
									Product.SalesPrice as SalePrice,
									Product.BasePrice,
									Product.Available,
									(Select SUM(Stock.OnStock) From Stock where Stock.ProductId = Product.Id) as OnStock,
									0 as Reserved,
									(Select SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.UnitQty) 
													- (IIF(WarehouseOrderItem.ReceivedQty is null, 0, WarehouseOrderItem.ReceivedQty) * WarehouseOrderItem.UnitQty)
													)  FROM WarehouseOrderItem 
											WHERE WarehouseOrderItem.ProductId = Product.Id 
												AND WarehouseOrderItem.OrderId IN 
													(Select WarehouseOrder.Id FROm WarehouseOrder where WarehouseOrder.Type = ''supplier''
															AND
															(WarehouseOrder.Status = ''ordered''
																OR WarehouseOrder.Status = ''inprogress''
																OR WarehouseOrder.Status = ''partiallyreceived'')
													)
									) as OnOrder,
									(select Warehouse.Name from Warehouse where Warehouse.Id IN (Select Stock.WarehouseId From Stock where Stock.ProductId = Product.Id) for json path) as WarehouseNames,
									(select WarehouseLocation.Name from WarehouseLocation where WarehouseLocation.Id IN (Select Stock.LocationId From Stock where Stock.ProductId = Product.Id) for json path) as LocationNames,
									(select WarehouseReceivedOrder.BatchNumber From WarehouseReceivedOrder where WarehouseReceivedOrder.ProductId = Product.Id for Json Path) as BatchNumbers,
									ProductSupplier.ArticleNumber as SupplierArticleNumber,
									Supplier.Name as SupplierName
									from Product
									LEFT JOIN  [dbo].ProductSupplier 
											ON 
												ProductSupplier.Id = (
													Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc
												)
									LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
									' + @CommonSearchQuery_1 + '
						As ProductsWithStocks
						' + @CommonSearchQuery_2 + '
			) AS ProductsWithStocks_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
			'
	 --QUERY TO GET TOTAL COUNT
    SET @CountQuery = N'select count(*) from (
							Select
									Product.Id as ProductId,
									Product.Number as ProductNumber,
									Product.Name as Description,
									Product.CostPrice,
									Product.SalesPrice as SalePrice,
									Product.BasePrice,
									Product.Available,
									(Select SUM(Stock.OnStock) From Stock where Stock.ProductId = Product.Id) as OnStock,
									0 as Reserved,
									(Select SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.UnitQty) 
													- (IIF(WarehouseOrderItem.ReceivedQty is null, 0, WarehouseOrderItem.ReceivedQty) * WarehouseOrderItem.UnitQty)
													)  FROM WarehouseOrderItem 
											WHERE WarehouseOrderItem.ProductId = Product.Id 
												AND WarehouseOrderItem.OrderId IN 
													(Select WarehouseOrder.Id FROm WarehouseOrder where WarehouseOrder.Type = ''supplier''
															AND
															(WarehouseOrder.Status = ''ordered''
																OR WarehouseOrder.Status = ''inprogress''
																OR WarehouseOrder.Status = ''partiallyreceived'')
													)
									) as OnOrder,
									(select Warehouse.Name from Warehouse where Warehouse.Id IN (Select Stock.WarehouseId From Stock where Stock.ProductId = Product.Id) for json path) as WarehouseNames,
									(select WarehouseLocation.Name from WarehouseLocation where WarehouseLocation.Id IN (Select Stock.LocationId From Stock where Stock.ProductId = Product.Id) for json path) as LocationNames,
									(select WarehouseReceivedOrder.BatchNumber From WarehouseReceivedOrder where WarehouseReceivedOrder.ProductId = Product.Id for Json Path) as BatchNumbers,
									ProductSupplier.ArticleNumber as SupplierArticleNumber,
									Supplier.Name as SupplierName
									from Product
									LEFT JOIN  [dbo].ProductSupplier 
											ON 
												ProductSupplier.Id = (
													Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc
												)
									LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
									' + @CommonSearchQuery_1 + '
						As ProductsWithStocks
						' + @CommonSearchQuery_2

 

    SET @SqlQuery = @SqlQuery + '; ' + @CountQuery

	--QUERY TO GET TOTAL COUNT
	EXEC sp_executesql @SqlQuery, N'@offset int, @limit int, @searchterm NVARCHAR(255), @sortColumn NVARCHAR(50), @sortOrder NVARCHAR(4), @warehouse int, @productid int', 
									@offset, @limit, @searchterm, @sortColumn, @sortOrder, @warehouse, @productid

	EXEC sp_recompile P_GetStocksPagination

END