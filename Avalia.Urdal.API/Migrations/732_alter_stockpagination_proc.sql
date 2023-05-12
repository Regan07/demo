ALTER PROCEDURE [dbo].[P_GetStocksPagination]
	@searchterm varchar(max),
	@warehouse int,
	@productid int,
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int
AS
BEGIN

	Declare @set_id as int;
	SET NOCOUNT ON;
	
	With Records as(Select
	Product.Id as ProductId,
	(Select SUM(Stock.OnStock) From Stock where Stock.ProductId = Product.Id) as OnStock,
	0 as Reserved,
	(Select SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.UnitQty) 
					- (IIF(WarehouseOrderItem.ReceivedQty is null, 0, WarehouseOrderItem.ReceivedQty) * WarehouseOrderItem.UnitQty)
					)  FROM WarehouseOrderItem 
			WHERE WarehouseOrderItem.ProductId = Product.Id 
				AND WarehouseOrderItem.OrderId IN 
					(Select WarehouseOrder.Id FROm WarehouseOrder where WarehouseOrder.Type = 'supplier' 
							AND
							(WarehouseOrder.Status = 'ordered' 
								OR WarehouseOrder.Status = 'inprogress' 
								OR WarehouseOrder.Status = 'partiallyreceived')
					)
	) as OnOrder,
	(select Warehouse.Name from Warehouse where Warehouse.Id IN (Select Stock.WarehouseId From Stock where Stock.ProductId = Product.Id) for json path) as WarehouseNames,
	(select WarehouseLocation.Name from WarehouseLocation where WarehouseLocation.Id IN (Select Stock.LocationId From Stock where Stock.ProductId = Product.Id) for json path) as LocationNames,
	(select WarehouseReceivedOrder.BatchNumber From WarehouseReceivedOrder where WarehouseReceivedOrder.ProductId = Product.Id for Json Path) as BatchNumbers,
	(Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc) as ProductSupplierId
	from Product
	Where  ( @warehouse = 0 or Product.Id IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId = @warehouse) )
	AND ( @productid = 0 or Product.Id = @productid) 
	AND Product.StockItem = 1
	)

	Select
	Records.ProductId,
	P.Number as ProductNumber,
	P.Name as Description,
	SalesPrice as SalePrice,
	P.CostPrice,
	BasePrice,
	Available,
	CostPrice,
	Available,
	OnOrder,
	OnStock, 
	--WarehouseIds,
	--LocationIds,
	Supplier.Name as SupplierName,
	ProductSupplier.ArticleNumber as SupplierArticleNumber,
	COUNT(Records.ProductId) over() as Total
	from Records

	LEFT Join Product P On P.Id = Records.ProductId
	LEFT JOIN ProductSupplier ON ProductSupplier.Id = Records.ProductSupplierId
	LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
	Where 
	
		(
		P.Number LIKE '%'+@searchterm+'%'
		OR P.Name LIKE '%'+@searchterm+'%'
		OR ProductSupplier.ArticleNumber LIKE '%'+@searchterm+'%'
		OR P.SalesPrice LIKE '%'+@searchterm+'%'
		OR OnStock LIKE '%'+@searchterm+'%'
		OR P.CostPrice LIKE '%'+@searchterm+'%'
		OR P.Available LIKE '%'+@searchterm+'%'
		OR Reserved LIKE '%'+@searchterm+'%'
		OR OnOrder LIKE '%'+@searchterm+'%'
		OR BatchNumbers LIKE '%'+@searchterm+'%'
		OR WarehouseNames LIKE '%'+@searchterm+'%'
		OR LocationNames LIKE '%'+@searchterm+'%'
		OR ProductSupplier.ArticleNumber LIKE '%'+@searchterm+'%'
		OR Supplier.Name LIKE '%'+@searchterm+'%'
		)
	ORDER BY 
	CASE WHEN @sortcolumn = 'productnumber' AND @order = 0 THEN P.Number END ASC,
	CASE WHEN @sortcolumn = 'productnumber' AND @order = 1 THEN P.Number END DESC,
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN P.Name END ASC,
	CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN P.Name END DESC,
	CASE WHEN @sortcolumn = 'saleprice' AND @order = 0 THEN SalesPrice END ASC,
	CASE WHEN @sortcolumn = 'saleprice' AND @order = 1 THEN SalesPrice END DESC,
	CASE WHEN @sortcolumn = 'costprice' AND @order = 0 THEN CostPrice END ASC,
	CASE WHEN @sortcolumn = 'costprice' AND @order = 1 THEN CostPrice END DESC,
	CASE WHEN @sortcolumn = 'onstock' AND @order = 0 THEN OnStock END ASC,
	CASE WHEN @sortcolumn = 'onstock' AND @order = 1 THEN OnStock END DESC,
	CASE WHEN @sortcolumn = 'onorder' AND @order = 0 THEN OnOrder END ASC,
	CASE WHEN @sortcolumn = 'onorder' AND @order = 1 THEN OnOrder END DESC,
	CASE WHEN @sortcolumn = 'oncustomerorder' AND @order = 0 THEN Reserved END ASC,
	CASE WHEN @sortcolumn = 'oncustomerorder' AND @order = 1 THEN Reserved END DESC,
	CASE WHEN @sortcolumn = 'available' AND @order = 0 THEN Available END ASC,
	CASE WHEN @sortcolumn = 'available' AND @order = 1 THEN Available END DESC,
	CASE WHEN @sortcolumn = 'suppliername' AND @order = 0 THEN Supplier.Name END ASC,
	CASE WHEN @sortcolumn = 'suppliername' AND @order = 1 THEN Supplier.Name END DESC,
	CASE WHEN @sortcolumn = 'supplierarticlenumber' AND @order = 0 THEN ProductSupplier.ArticleNumber END ASC,
	CASE WHEN @sortcolumn = 'supplierarticlenumber' AND @order = 1 THEN ProductSupplier.ArticleNumber END DESC
	offset @offset rows
	FETCH NEXT @limit rows only

END