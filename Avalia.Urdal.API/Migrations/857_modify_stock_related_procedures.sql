ALTER PROCEDURE [dbo].[P_GetOrderOverviewsForStockListPage]
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT OrderOverview.Id,
	OrderOverview.Qty,
	OrderOverview.Order_Id,
	OrderOverview.Product_Id,
	OrderOverview.WarehouseId,
	OrderOverview.LocationId

	FROM OrderOverview 
	WHERE		(
					(OrderOverview.Invoice_Id IS NULL OR OrderOverview.Invoice_Id = 0) OR
					(OrderOverview.Invoice_Id IS NOT NULL AND OrderOverview.Invoice_Id IN (Select Invoice.Id FROM Invoice where Invoice.Type = 1 -- 1 => invoice type
																														AND Invoice.Status = 'draft'))
				)
			AND (
					OrderOverview.Order_Id IN (Select [Order].Id FROM [Order] WHERE [Order].Status NOT IN (Select OrderStatusList.Id FROM OrderStatusList Where OrderStatusList.IsClosed = 1))
				)
END

GO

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
	DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)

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
	
    -- SET @SqlQuery = @SqlQuery

	--QUERY TO GET TOTAL COUNT
	EXEC sp_executesql @SqlQuery, N'@offset int, @limit int, @searchterm NVARCHAR(255), @sortColumn NVARCHAR(50), @sortOrder NVARCHAR(4), @warehouse int, @productid int', 
									@offset, @limit, @searchterm, @sortColumn, @sortOrder, @warehouse, @productid

	EXEC sp_recompile P_GetStocksPagination

END

GO