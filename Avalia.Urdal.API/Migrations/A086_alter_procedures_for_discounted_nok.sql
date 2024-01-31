ALTER PROCEDURE [dbo].[P_GetBatchHistoryPaginationCount]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@sortcolumn varchar(50),
	@order int,
	@productId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS (
	SELECT 
	ProductStockHistory.Id,
	ProductStockHistory.OrderId,
	ProductStockHistory.[Type],
	ProductStockHistory.ProductId,
	ProductStockHistory.WarehouseId,
	ProductStockHistory.LocationId,
	ProductStockHistory.BatchNumber,
	ProductStockHistory.Qty,
	ProductStockHistory.Date,
	ProductStockHistory.LocationName as LocationName,
	ProductStockHistory.FromLocation as FromLocationId,
	ProductStockHistory.FromLocationName as FromLocationName,
	Warehouse.Name as WarehouseName,
	ProductStockHistory.DiscountedNOK as ProductCostPrice,
	--ProductStockHistory.CostPriceNOK as ProductCostPrice,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select WarehouseOrder.Number FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
		, (Select CAST([Order].Number AS Varchar(50)) FROM [Order] Where [Order].Id = ProductStockHistory.OrderId)) as OrderNumber,
		IIF(ProductStockHistory.Type = 'warehouse', 
		(Select WarehouseOrder.Type FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
		, 'order') as WarehouseOrder_Type,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select Warehouse.Name FROM Warehouse Where Warehouse.Id = 
				(Select WarehouseOrder.DestinationWarehouseId FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
				), '') as ToWarehouseName,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select Customer.Name FROM Customer Where Customer.Id = 
				(Select WarehouseOrder.SupplierId FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
				), (Select Customer.Name FROM Customer Where Customer.Id = 
				(Select [Order].CustomerId FROM [Order] Where [Order].Id = ProductStockHistory.OrderId)
				)) as CustomerName

	FROM ProductStockHistory
	LEFT JOIN Warehouse On Warehouse.Id = ProductStockHistory.WarehouseId
	WHERE ProductStockHistory.ProductId = @productId
	)

	Select
	COUNT(*) AS Total
	FROM Records
	WHERE
	OrderNumber LIKE '%'+@search+'%'
	OR LocationName LIKE '%'+@search+'%'
	OR WarehouseName LIKE '%'+@search+'%'
	OR ToWarehouseName LIKE '%'+@search+'%'
	OR BatchNumber LIKE '%'+@search+'%'
	OR FromLocationName LIKE '%'+@search+'%'
	OR CustomerName LIKE '%'+@search+'%'
END

GO

ALTER PROCEDURE [dbo].[P_PaginateProductBatchHistories]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@sortcolumn varchar(50),
	@order int,
	@productId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS (
	SELECT 
	ProductStockHistory.Id,
	ProductStockHistory.OrderId,
	ProductStockHistory.[Type],
	ProductStockHistory.ProductId,
	ProductStockHistory.WarehouseId,
	ProductStockHistory.LocationId,
	ProductStockHistory.BatchNumber,
	ProductStockHistory.Qty,
	ProductStockHistory.Date,
	ProductStockHistory.LocationName as LocationName,
	ProductStockHistory.FromLocation as FromLocationId,
	ProductStockHistory.FromLocationName as FromLocationName,
	Warehouse.Name as WarehouseName,
	ProductStockHistory.DiscountedNOK as ProductCostPrice,
	--ProductStockHistory.CostPriceNOK as ProductCostPrice,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select WarehouseOrder.Number FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
		,IIF(ProductStockHistory.Type = 'production',
			(Select ProductionOrder.Number FROM ProductionOrder Where ProductionOrder.Id = ProductStockHistory.OrderId),
			(Select CAST([Order].Number AS Varchar(50)) FROM [Order] Where [Order].Id = ProductStockHistory.OrderId)))
	as OrderNumber,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select WarehouseOrder.Type FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
		, 'order') as WarehouseOrder_Type,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select Warehouse.Name FROM Warehouse Where Warehouse.Id = 
				(Select WarehouseOrder.DestinationWarehouseId FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
				), '') as ToWarehouseName,
	IIF(ProductStockHistory.Type = 'warehouse', 
		(Select Customer.Name FROM Customer Where Customer.Id = 
				(Select WarehouseOrder.SupplierId FROM WarehouseOrder Where WarehouseOrder.Id = ProductStockHistory.OrderId)
				), (Select Customer.Name FROM Customer Where Customer.Id = 
				(Select [Order].CustomerId FROM [Order] Where [Order].Id = ProductStockHistory.OrderId)
				)) as CustomerName

	FROM ProductStockHistory
	LEFT JOIN Warehouse On Warehouse.Id = ProductStockHistory.WarehouseId
	LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = ProductStockHistory.LocationId
	WHERE ProductStockHistory.ProductId = @productId
	)

	Select
	Records.Id,
	Records.OrderId,
	Records.OrderNumber,
	Records.Type,
	Records.ProductId,
	Records.ProductCostPrice,
	Records.WarehouseId,
	Records.LocationId,
	Records.BatchNumber,
	Records.Qty,
	Records.Date,
	Records.LocationName,
	FromLocationId,
	FromLocationName,
	Records.WarehouseName,
	Records.ToWarehouseName,
	Records.WarehouseOrder_Type,
	Records.CustomerName,
	count(Id) over() as Total
	FROM Records
	WHERE
	OrderNumber LIKE '%'+@search+'%'
	OR LocationName LIKE '%'+@search+'%'
	OR WarehouseName LIKE '%'+@search+'%'
	OR ToWarehouseName LIKE '%'+@search+'%'
	OR BatchNumber LIKE '%'+@search+'%'
	OR FromLocationName LIKE '%'+@search+'%'
	OR CustomerName LIKE '%'+@search+'%'
	ORDER BY
	CASE WHEN @sortcolumn = 'ordernumber' AND @order = 0 THEN OrderNumber END ASC,
	CASE WHEN @sortcolumn = 'ordernumber' AND @order = 1 THEN OrderNumber END DESC,
	CASE WHEN @sortcolumn = 'batchnumber' AND @order = 0 THEN BatchNumber END ASC,
	CASE WHEN @sortcolumn = 'batchnumber' AND @order = 1 THEN BatchNumber END DESC,
	CASE WHEN @sortcolumn = 'warehousename' AND @order = 0 THEN WarehouseName END ASC,
	CASE WHEN @sortcolumn = 'warehousename' AND @order = 1 THEN WarehouseName END DESC,
	CASE WHEN @sortcolumn = 'towarehousename' AND @order = 0 THEN ToWarehouseName END ASC,
	CASE WHEN @sortcolumn = 'towarehousename' AND @order = 1 THEN ToWarehouseName END DESC,
	CASE WHEN @sortcolumn = 'locationname' AND @order = 0 THEN LocationName END ASC,
	CASE WHEN @sortcolumn = 'locationname' AND @order = 1 THEN LocationName END DESC,
	CASE WHEN @sortcolumn = 'qty' AND @order = 0 THEN Qty END ASC,
	CASE WHEN @sortcolumn = 'qty' AND @order = 1 THEN Qty END DESC,
	CASE WHEN @sortcolumn = 'date' AND @order = 0 THEN Date END ASC,
	CASE WHEN @sortcolumn = 'date' AND @order = 1 THEN Date END DESC,
	CASE WHEN @sortcolumn = 'fromlocationname' AND @order = 0 THEN FromLocationName END ASC,
	CASE WHEN @sortcolumn = 'fromlocationname' AND @order = 1 THEN FromLocationName END DESC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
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
	--Product.CostPrice AS CostPriceNOK,
	ProductWorkFlow.Is_Generate_WIN as ProductWorkflow_Is_Generate_Win,
    ROUND(([ProductSupplier].Discounted / (Select IIF(UnitMatrix.Qty is null, 1, UnitMatrix.Qty) FROM UnitMatrix where UnitMatrix.Id = ProductSupplier.UnitId)), 2) AS Discounted,
	[ProductSupplier].RealCostNOK as CostPriceNOK,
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
	--Product.CostPrice AS CostPriceNOK,
	ProductWorkFlow.Is_Generate_WIN as ProductWorkflow_Is_Generate_Win,
    ROUND(([ProductSupplier].Discounted / (Select IIF(UnitMatrix.Qty is null, 1, UnitMatrix.Qty) FROM UnitMatrix where UnitMatrix.Id = ProductSupplier.UnitId)), 2) AS Discounted,
	[ProductSupplier].RealCostNOK as CostPriceNOK,
    [ProductSupplier].SupplierId,
	[ProductSupplier].ArticleNumber As SupplierArticleNumber,
    CurrencyList.Name AS CurrencyName,
	[ProductSupplier].CurrencyId as SupplierCurrencyId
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