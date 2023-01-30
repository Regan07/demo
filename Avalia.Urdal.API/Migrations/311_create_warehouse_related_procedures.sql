CREATE PROCEDURE [dbo].[P_GetSupplierProductAndPackages]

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

END

GO

CREATE PROCEDURE [dbo].[P_PaginateProductBatchHistories]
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
	ProductStockHistory.CostPriceNOK as ProductCostPrice,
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
	Records.CustomerName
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

CREATE PROCEDURE [dbo].[P_GetBatchHistoryPaginationCount]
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
	ProductStockHistory.CostPriceNOK as ProductCostPrice,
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

CREATE PROCEDURE [dbo].[P_SearchNewCCSheetProduct]
	-- Add the parameters for the stored procedure here
	@ccsheet_id int,
	@term varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT Product.Id,
	Number,
	Product.Name,
	UnitId,
	P_Unit.Name AS UnitName,
	Product.IsActive
	From [dbo].Product
	LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
	Where 
	Product.Id NOT IN (SELECT CCSheetItem.ProductId FROM CCSheetItem WHERE CCSheetItem.CCSheetId = @ccsheet_id)
	AND
	(
		Product.Number LIKE '%'+@term+'%'
		OR CONCAT(Product.Number, ' ', Product.Name) LIKE '%'+@term+'%'
		OR Product.Name LIKE '%'+@term+'%'
	)
	ORDER BY Product.Number
END

GO

CREATE PROCEDURE [dbo].[P_PaginateCCSheetItems]
	-- Add the parameters for the stored procedure here
	@ccsheet_id int,
	@location_id int,
	@get_only_mismatching bit,
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	CCSheetItem.Id,
	CCSheetItem.BatchNumber,
	CCSheetItem.CCSheetId,
	CCSheetItem.Counted,
	CCSheetItem.LocationId,
	CCSheetItem.OnStock,
	CCSheetItem.ProductId,
	CCSheetItem.SalesPrice,
	Product.Number as ProductNumber,
	Product.Name as ProductName,
	Product.BatchRequired as ProductHasBatch,
	ProductUnit.Name as ProductUnit,
	WarehouseLocation.Name as LocationName,
	IIF(@get_only_mismatching = 1, IIF(CCSheetItem.OnStock - CCSheetItem.Counted = 0, 0, 1), 0) AS CountedFilter
	FROM CCSheetItem
	LEFT JOIN Product ON CCSheetItem.ProductId = Product.Id
	LEFT JOIN ProductUnit On ProductUnit.Id = Product.UnitId
	LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = CCSheetItem.LocationId
	WHERE CCSheetItem.CCSheetId = @ccsheet_id 
	AND ( @location_id = 0 or CCSheetItem.LocationId = @location_id) 
	)

	SELECT 
	Records.Id,
	Records.BatchNumber,
	Records.CCSheetId,
	Records.Counted,
	Records.LocationId,
	Records.OnStock,
	Records.ProductId,
	Records.SalesPrice,
	Records.ProductNumber,
	Records.ProductName,
	Records.ProductHasBatch,
	Records.ProductUnit,
	Records.LocationName,
	count(Id) over() as Total
	FROM Records
	WHERE
	@get_only_mismatching = Records.CountedFilter
	AND
	(
        BatchNumber LIKE '%'+@search+'%'
		OR LocationName LIKE '%'+@search+'%'
		OR Counted LIKE '%'+@search+'%'
		OR OnStock LIKE '%'+@search+'%'
		OR SalesPrice LIKE '%'+@search+'%'
		OR ProductNumber LIKE '%'+@search+'%'
		OR ProductName LIKE '%'+@search+'%'
		OR ProductUnit LIKE '%'+@search+'%'
    )
	ORDER BY
	CASE WHEN @sortcolumn = 'productname' AND @order = 0 THEN ProductName END ASC,
    CASE WHEN @sortcolumn = 'productname' AND @order = 1 THEN ProductName END DESC,
	CASE WHEN @sortcolumn = 'batchnumber' AND @order = 0 THEN BatchNumber END ASC,
    CASE WHEN @sortcolumn = 'batchnumber' AND @order = 1 THEN BatchNumber END DESC,
	CASE WHEN @sortcolumn = 'counted' AND @order = 0 THEN Counted END ASC,
    CASE WHEN @sortcolumn = 'counted' AND @order = 1 THEN Counted END DESC,
	CASE WHEN @sortcolumn = 'onstock' AND @order = 0 THEN OnStock END ASC,
    CASE WHEN @sortcolumn = 'onstock' AND @order = 1 THEN OnStock END DESC,
	CASE WHEN @sortcolumn = 'salesprice' AND @order = 0 THEN SalesPrice END ASC,
    CASE WHEN @sortcolumn = 'salesprice' AND @order = 1 THEN SalesPrice END DESC,
    CASE WHEN @sortcolumn = 'productnumber' AND @order = 0 THEN ProductNumber END ASC,
    CASE WHEN @sortcolumn = 'productnumber' AND @order = 1 THEN ProductNumber END DESC,
	CASE WHEN @sortcolumn = 'productunit' AND @order = 0 THEN ProductUnit END ASC,
    CASE WHEN @sortcolumn = 'productunit' AND @order = 1 THEN ProductUnit END DESC,
	CASE WHEN @sortcolumn = 'locationname' AND @order = 0 THEN LocationName END ASC,
    CASE WHEN @sortcolumn = 'locationname' AND @order = 1 THEN LocationName END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

END

GO

CREATE PROCEDURE [dbo].[P_GetProductStockRecords]
    -- Add the parameters for the stored procedure here
    @product_id int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

 

    -- Main Product Part
    SELECT 
        Stock.ProductId, Stock.WarehouseId, Stock.LocationId, Stock.OnStock as OnStock,
        CONCAT(ISNULL(Product.Number + ' - ', ''), Product.Name) AS ProductName,
        Product.HS as ProductHS,
        Product.COO as ProductCOO,
        Product.Barcode as ProductBarcode,
        Product.MinStock as ProductMinQty,
        Warehouse.Name as WarehouseName,
        W_Location.Name as LocationName,
        Customer.Name as SupplierName,
        ProductSupplier.ArticleNumber as SupplierArtNumber
    From Product
    LEFT JOIN [dbo].[Stock] Stock ON Stock.ProductId = Product.Id
    LEFT JOIN [dbo].[ProductSupplier] ProductSupplier ON ProductSupplier.ProductId = Product.Id AND ProductSupplier.IsMain = '1'
    LEFT JOIN [dbo].[Customer] Customer ON Customer.Id = ProductSupplier.SupplierId
    LEFT JOIN [dbo].[Warehouse] Warehouse ON Warehouse.Id = Stock.WarehouseId
    LEFT JOIN [dbo].[WarehouseLocation] W_Location ON W_Location.Id = Stock.LocationId
    WHERE Product.Id = @product_id

 

    -- Customer Orders Part
    SELECT 
        ORD.Number, ORD.OrderDate, ORD.DeliveryDate,
        Customer.Name as CustomerName,
        (Select SUM(OrderMaterial.PickedQty) FROM OrderMaterial 
                where OrderMaterial.OrderId = ORD.Id AND OrderMaterial.ProductId = @product_id) AS PickedQty
    From [dbo].[Order] as ORD
    LEFT JOIN [dbo].[Customer] Customer ON Customer.Id = ORD.CustomerId
    WHERE ORD.Id IN (Select TOP(1)(OrderMaterial.OrderId) FROM OrderMaterial 
                where OrderMaterial.OrderId = ORD.Id AND OrderMaterial.ProductId = @product_id )
    ORDER BY ORD.Number DESC

 

    -- Supplier Orders Part
    SELECT 
        WO.Number, WO.SupplierId, Customer.Name as SupplierName, WRO.ReceivedQty,  WO.OrderDate
    From WarehouseReceivedOrder AS WRO
    LEFT JOIN [dbo].[WarehouseOrderItem] OI ON OI.Id = WRO.OrderItemId
    LEFT JOIN [dbo].[WarehouseOrder] WO ON WO.Id = OI.OrderId
    LEFT JOIN [dbo].[Product] Product ON Product.Id = WRO.ProductId
    LEFT JOIN [dbo].[Customer] Customer ON Customer.Id = WO.SupplierId
    LEFT JOIN [dbo].[Warehouse] Warehouse ON Warehouse.Id = WRO.WarehouseId
    LEFT JOIN [dbo].[WarehouseLocation] W_Location ON W_Location.Id = WRO.LocationId
    WHERE WRO.ProductId = @product_id AND WO.Type = 'supplier'
    ORDER BY WO.Number DESC
END

GO

CREATE PROCEDURE [dbo].[P_SearchForProduct]
	-- Add the parameters for the stored procedure here
	@id int,
	@term varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT Product.Id,
	Number,
	Product.Name,
	UnitId,
	P_Unit.Name AS UnitName,
	Product.IsActive,
	Product.CostPrice,
	Product.SalesPrice,
	Product.OpenStructure,
	Product.Type
	From [dbo].Product
	LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
	WHERE Product.Id != @id AND Product.IsActive = 1
	AND
	(
		Product.Number LIKE '%'+@term+'%'
		OR CONCAT(Product.Number, ' ', Product.Name) LIKE '%'+@term+'%'
		OR Product.Name LIKE '%'+@term+'%'
	)
	ORDER BY Product.Number
END

GO

CREATE PROCEDURE [dbo].[P_GetStocksPagination]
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
	(select WarehouseReceivedOrder.BatchNumber From WarehouseReceivedOrder where WarehouseReceivedOrder.ProductId = Product.Id for Json Path) as BatchNumbers
	from Product
	Where  ( @warehouse = 0 or Product.Id IN (Select Stock.ProductId FROM Stock where Stock.WarehouseId = @warehouse) )
	AND ( @productid = 0 or Product.Id = @productid) 
	)

	Select
	ProductId,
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
	COUNT(ProductId) over() as Total
	from Records

	LEFT Join Product P On P.Id = Records.ProductId

	Where 
	(OnStock != 0 OR OnOrder != 0)
	AND
		(
		P.Number LIKE '%'+@searchterm+'%'
		OR P.Name LIKE '%'+@searchterm+'%'
		OR P.SalesPrice LIKE '%'+@searchterm+'%'
		OR OnStock LIKE '%'+@searchterm+'%'
		OR P.CostPrice LIKE '%'+@searchterm+'%'
		OR P.Available LIKE '%'+@searchterm+'%'
		OR Reserved LIKE '%'+@searchterm+'%'
		OR OnOrder LIKE '%'+@searchterm+'%'
		OR BatchNumbers LIKE '%'+@searchterm+'%'
		OR WarehouseNames LIKE '%'+@searchterm+'%'
		OR LocationNames LIKE '%'+@searchterm+'%'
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
	CASE WHEN @sortcolumn = 'available' AND @order = 1 THEN Available END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END

GO

CREATE PROCEDURE [dbo].[P_GetProductByOrdersWithQty]
	@order_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
	WarehouseOrderItem.OrderId as Id,
	Product.Id as ProductId,
	Product.Name AS ProductName, 
	Product.Number AS ProductNumber, 
	ProductUnit.Name as UnitName,
	WarehouseOrderItem.Id as ItemId,
	WarehouseOrderItem.Qty AS OrderedQty,
	(Select SUM (WarehouseReceivedOrder.ReceivedQty) FROM WarehouseReceivedOrder where WarehouseReceivedOrder.OrderItemId = WarehouseOrderItem.Id) as ReceivedQty,
	(Select SUM (WarehouseAdjustOrder.PickedQty) FROM WarehouseAdjustOrder where WarehouseAdjustOrder.OrderItemId = WarehouseOrderItem.Id) as PickedQty
	FROM WarehouseOrderItem
	LEFT JOIN Product On Product.Id = WarehouseOrderItem.ProductId
	LEFT JOIN ProductUnit ON ProductUnit.Id = Product.UnitId
	WHERE WarehouseOrderItem.OrderId = @order_id
END

GO

CREATE PROCEDURE [dbo].[P_GetTransferOrdersForPWA]
	@offset int,
	@limit int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		WO.Id, WO.Number, WO.OrderDate, SRC_Warehouse.Name as SourceWarehouse, DEST_Warehouse.Name as DestWarehouse
	From WarehouseOrder AS WO
	LEFT JOIN [dbo].[Warehouse] SRC_Warehouse ON SRC_Warehouse.Id = WO.WarehouseId
	LEFT JOIN [dbo].[Warehouse] DEST_Warehouse ON DEST_Warehouse.Id = WO.DestinationWarehouseId
	WHERE (WO.Type = 'transfer' AND WO.Status != 'draft' AND WO.Status != 'received') ORDER BY WO.Number DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END

GO

CREATE PROCEDURE [dbo].[P_GetAdjustmentOrdersForPWA]
	@offset int,
	@limit int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		WO.Id, WO.Number, WO.OrderDate, Warehouse.Name as WarehouseName,
		(SELECT SUM(WarehouseAdjustOrder.PickedQty) FROM WarehouseAdjustOrder WHERE WarehouseAdjustOrder.OrderItemId IN 
		(SELECT WarehouseOrderItem.Id FROM WarehouseOrderItem WHERE WarehouseOrderItem.OrderId = WO.Id)
		) AS Qty
	From WarehouseOrder AS WO
	LEFT JOIN Warehouse On Warehouse.Id = WO.WarehouseId
	WHERE (WO.Type = 'adjustment' AND WO.Status != 'received') ORDER BY WO.Number DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END

GO

CREATE PROCEDURE [dbo].[P_GetAdjustmentOrdersCountForPWA]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT 
		WO.Id, WO.Number, WO.OrderDate, Warehouse.Name as WarehouseName,
		(SELECT SUM(WarehouseAdjustOrder.PickedQty) FROM WarehouseAdjustOrder WHERE WarehouseAdjustOrder.OrderItemId IN 
		(SELECT WarehouseOrderItem.Id FROM WarehouseOrderItem WHERE WarehouseOrderItem.OrderId = WO.Id)
		) AS Qty
		From WarehouseOrder AS WO
		LEFT JOIN Warehouse On Warehouse.Id = WO.WarehouseId
		WHERE (WO.Type = 'adjustment' AND WO.Status != 'received')
	)
	SELECT COUNT(*) AS Total FROM Records
END

GO

CREATE PROCEDURE [dbo].[P_GetTransferOrdersCountForPWA]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT 
			WO.Id, WO.Number, WO.OrderDate, SRC_Warehouse.Name as SourceWarehouse, DEST_Warehouse.Name as DestWarehouse
		From WarehouseOrder AS WO
		LEFT JOIN [dbo].[Warehouse] SRC_Warehouse ON SRC_Warehouse.Id = WO.WarehouseId
		LEFT JOIN [dbo].[Warehouse] DEST_Warehouse ON DEST_Warehouse.Id = WO.DestinationWarehouseId
		WHERE (WO.Type = 'transfer' AND WO.Status != 'draft' AND WO.Status != 'received')
	)
	SELECT COUNT(*) AS Total FROM Records
END

GO

CREATE PROCEDURE [dbo].[P_GetSupplierOrdersWithQty]
	@offset int,
	@limit int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		WO.Id, WO.Number, WO.SupplierId, Customer.Name as SupplierName, WO.OrderDate,
		(SELECT SUM(WarehouseReceivedOrder.ReceivedQty) FROM WarehouseReceivedOrder WHERE WarehouseReceivedOrder.OrderItemId IN 
		(SELECT WarehouseOrderItem.Id FROM WarehouseOrderItem WHERE WarehouseOrderItem.OrderId = WO.Id)
		) AS ReceivedQty
	From WarehouseOrder AS WO
	LEFT JOIN [dbo].[Customer] Customer ON Customer.Id = WO.SupplierId
	WHERE (WO.Type = 'supplier' AND WO.Status != 'draft' AND WO.Status != 'received') ORDER BY WO.Number DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END

GO

CREATE PROCEDURE [dbo].[P_GetSupplierOrdersWithQtyCount]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT 
			WO.Number, WO.SupplierId, Customer.Name as SupplierName, WO.OrderDate,
			(SELECT SUM(WarehouseReceivedOrder.ReceivedQty) FROM WarehouseReceivedOrder WHERE WarehouseReceivedOrder.OrderItemId IN 
			(SELECT WarehouseOrderItem.Id FROM WarehouseOrderItem WHERE WarehouseOrderItem.OrderId = WO.Id)
			) AS ReceivedQty
		From WarehouseOrder AS WO
		LEFT JOIN [dbo].[Customer] Customer ON Customer.Id = WO.SupplierId
		WHERE (WO.Type = 'supplier' AND WO.Status != 'draft' AND WO.Status != 'received')
	)
	SELECT COUNT(*) AS Total FROM Records
END

GO

CREATE PROCEDURE [dbo].[P_PaginateWarehouseOrders]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@status varchar(50),
	@type varchar(50),
	@sortcolumn varchar(50),
	@order int,
	@ids varchar(MAX)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.

    DECLARE @TypeArray AS TABLE (id varchar(80));
	Insert into @TypeArray(id) (SELECT * FROM [dbo].SplitString(@ids, ','))

	SET NOCOUNT ON;

	WITH Records AS(
	SELECT
	[WarehouseOrder].Id,
	[WarehouseOrder].Number,
	[WarehouseOrder].OrderDate,
	[WarehouseOrder].Priority,
	[WarehouseOrder].Status,
	[WarehouseOrder].Type,
	[WarehouseOrder].Comments,
	[User].Name as Responsible,
	[WarehouseOrder].WarehouseId as WarehouseId,
	[WarehouseOrder].DestinationWarehouseId as DestinationWarehouseId,
	IIF(@status is NULL, [WarehouseOrder].Status, @status) As Status_Filter,
	IIF(@type is NULL, [WarehouseOrder].Type, @type) As Type_Filter,
	-- IIF(@ids = '', '', [WarehouseOrder].Id) AS IdFilter,
	Customer.Name as Supplier_Name,
	Customer.Email as Supplier_Email,
	Customer.Language as Supplier_Language,
	SourceWarehouse.Name as Warehouse_Name,
	DestinationWarehouse.Name as Destination_Warehouse_Name,

	( Select TOP(1) CustomerAddress.Address1 FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsDefault = 1) as Supplier_Address,
	( Select TOP(1) CustomerAddress.Address2 FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsDefault = 1) as Supplier_Address2,
	( Select TOP(1) CustomerAddress.PostCode FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsDefault = 1) as Supplier_PostCode,
	( Select TOP(1) CustomerAddress.City FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsDefault = 1) as Supplier_City,
	( Select TOP(1) CustomerAddress.Country FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsDefault = 1) as Supplier_Country

	FROM [WarehouseOrder]
    RIGHT JOIN @TypeArray On ([@TypeArray].id = '') OR [@TypeArray].id = [WarehouseOrder].Id
	LEFT JOIN Customer ON [WarehouseOrder].SupplierId = Customer.Id
	LEFT JOIN [User] ON [WarehouseOrder].Responsible = [User].Id
	LEFT JOIN Warehouse as SourceWarehouse ON [WarehouseOrder].WarehouseId = SourceWarehouse.Id
	LEFT JOIN Warehouse as DestinationWarehouse ON [WarehouseOrder].DestinationWarehouseId = DestinationWarehouse.Id
	WHERE [WarehouseOrder].Id != 0
	), 
	CTE_Results AS ( Select 
	Id,
	Number,
	OrderDate,
	Priority,
	Status,
	Type,
	Comments,
	Responsible,
	WarehouseId,
	DestinationWarehouseId,
	Supplier_Email,
	Supplier_Language,
	Supplier_Address,
	Supplier_Address2,
	Supplier_PostCode,
	Supplier_City,
	Supplier_Country,
	IIF(Type = 'adjustment' OR Type = 'transfer', Warehouse_Name, Supplier_Name) as Supplier_Name,
	IIF(Type = 'transfer', Destination_Warehouse_Name, Warehouse_Name) as Warehouse_Name
	FROM Records)

	Select 
	Id,
	Number,
	OrderDate,
	Priority,
	Status,
	Type,
	Comments,
	Responsible,
	WarehouseId,
	DestinationWarehouseId,
	Supplier_Email,
	Supplier_Language,
	Supplier_Address,
	Supplier_Address2,
	Supplier_PostCode,
	Supplier_City,
	Supplier_Country,
	Supplier_Name,
	Warehouse_Name,
	count(Id) over() as Total
 	FROM Records
	WHERE 
	(Status_Filter = Status AND Type_Filter = Type)
	AND
	(
	   Number LIKE '%'+@search+'%' 
	OR OrderDate LIKE '%'+@search+'%' 
	OR Priority LIKE '%'+@search+'%' 
	OR Supplier_Name LIKE '%'+@search+'%'  
	OR Warehouse_Name LIKE '%'+@search+'%' 
	)
	ORDER BY
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'orderdate' AND @order = 0 THEN OrderDate END ASC,
	CASE WHEN @sortcolumn = 'orderdate' AND @order = 1 THEN OrderDate END DESC,
	CASE WHEN @sortcolumn = 'priority' AND @order = 0 THEN Priority END ASC,
	CASE WHEN @sortcolumn = 'priority' AND @order = 1 THEN Priority END DESC,
	CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,
	CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,
	CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
	CASE WHEN @sortcolumn = 'supplier_name' AND @order = 0 THEN Supplier_Name END ASC,
	CASE WHEN @sortcolumn = 'supplier_name' AND @order = 1 THEN Supplier_Name END DESC,
	CASE WHEN @sortcolumn = 'warehouse_name' AND @order = 0 THEN Warehouse_Name END ASC,
	CASE WHEN @sortcolumn = 'warehouse_name' AND @order = 1 THEN Warehouse_Name END DESC,
	CASE WHEN @sortcolumn = 'responsible' AND @order = 0 THEN Responsible END ASC,
	CASE WHEN @sortcolumn = 'responsible' AND @order = 1 THEN Responsible END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END
GO