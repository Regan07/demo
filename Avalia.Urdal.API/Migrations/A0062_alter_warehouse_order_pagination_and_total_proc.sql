ALTER PROCEDURE [dbo].[P_PaginateWarehouseOrders]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),  
	@status varchar(50),
	@type varchar(50),
	@ids varchar(MAX),
	@warehouseIds varchar(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.


	DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX);
	DECLARE @supplierOrderTotal NVARCHAR(MAX);
	DECLARE @adjustmentOrderTotal NVARCHAR(MAX);

	SET @CommonSearchQuery = '
	   WHERE 
		(
		   Number LIKE ''%''+@search+''%'' 
			OR OrderDate LIKE ''%''+@search+''%'' 
			OR Estimated_Date LIKE ''%''+@search+''%'' 
			OR Confirmed_Date LIKE ''%''+@search+''%'' 
			OR Priority LIKE ''%''+@search+''%'' 
			OR Supplier_Name LIKE ''%''+@search+''%''  
			OR Responsible_Name LIKE ''%''+@search+''%''  
			OR Warehouse_Name LIKE ''%''+@search+''%'' 
			OR SalesReference LIKE ''%''+@search+''%'' 
			OR Labeled LIKE ''%''+@search+''%'' 
			OR FacilityAddress_ShortName LIKE ''%''+@search+''%'' 
			OR FacilityBuildingAddress_Address  LIKE ''%''+@search+''%'' 
			OR Internal_Comments  LIKE ''%''+@search+''%'' 
		)
    '

	SET @supplierOrderTotal = '(Select 
				SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.UnitQty) * IIF(WarehouseOrderItem.Discounted is not null and WarehouseOrderItem.Discounted != 0, WarehouseOrderItem.Discounted, WarehouseOrderItem.CostPrice)) 
				FROM WarehouseOrderItem 
				where WarehouseOrderItem.OrderId = [WarehouseOrder].Id)'

	SET @adjustmentOrderTotal = '(Select 
				SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.CostPrice))
				FROM WarehouseOrderItem 
				where WarehouseOrderItem.OrderId = [WarehouseOrder].Id)'

	SET @SqlQuery =  '
    SELECT 
		ResultsWithRowNumbers_2.*
        FROM  (SELECT *, 
			ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum 
		FROM (
        SELECT
			[WarehouseOrder].*,

			[User].Name as Responsible_Name,

			IIF([WarehouseOrder].Type = ''adjustment'', '+ @adjustmentOrderTotal +', '+ @supplierOrderTotal +')  as WarehouseOrderTotalSum,

			-- Customer.Name as Supplier_Name,
			IIF([WarehouseOrder].Type = ''adjustment'' OR [WarehouseOrder].Type = ''transfer'', SourceWarehouse.Name, Customer.Name) as Supplier_Name,
			Customer.Language as Supplier_Language,
			Customer.Email as Supplier_Email,

			-- SourceWarehouse.Name as Warehouse_Name,
			IIF([WarehouseOrder].Type = ''transfer'', DestinationWarehouse.Name, SourceWarehouse.Name) as Warehouse_Name,
			DestinationWarehouse.Name as Destination_Warehouse_Name,
	
			[Customer_Address].Address1 as Customer_Address,
			[Customer_Address].Address2 as Customer_Address2,
			[Customer_Address].PostCode as Customer_Postcode,
			[Customer_Address].City as Customer_City,
			[Customer_Address].Country as Customer_Country,

			[FA].Short_Name as FacilityAddress_ShortName,
			[FA].Address as FacilityAddress_Address,
			[FA].Zip as FacilityAddress_Zip,
			[FA].City as FacilityAddress_City,

			BuildingAddress.Address1 as FacilityBuildingAddress_Address,
			BuildingAddress.Address2 as FacilityBuildingAddress_Address2,
			BuildingAddress.PostCode as FacilityBuildingAddress_Postcode,
			BuildingAddress.City as FacilityBuildingAddress_City,
			BuildingAddress.Country as FacilityBuildingAddress_Country,

			DeliverToCustomer.Name as DeliverTo_Name,

			CONCAT(SupplierContact.FirstName, '' '', SupplierContact.LastName) as SupplierContactName,

			Supplier_Address.Address1 as Supplier_Address,
			Supplier_Address.Address2 as Supplier_Address2,
			Supplier_Address.PostCode as Supplier_PostCode,
			Supplier_Address.City as Supplier_City,
			Supplier_Address.Country as Supplier_Country

			FROM [WarehouseOrder]

			LEFT JOIN Customer ON [WarehouseOrder].SupplierId = Customer.Id
			LEFT JOIN [User] ON [WarehouseOrder].Responsible = [User].Id
			LEFT JOIN Warehouse as SourceWarehouse ON [WarehouseOrder].WarehouseId = SourceWarehouse.Id
			LEFT JOIN Warehouse as DestinationWarehouse ON [WarehouseOrder].DestinationWarehouseId = DestinationWarehouse.Id
			LEFT JOIN CustomerAddress as [Customer_Address] ON [WarehouseOrder].DeliveryAddress = [Customer_Address].Id
			LEFT JOIN Building as [FA] ON [WarehouseOrder].FacilityAddress = [FA].Id
			LEFT JOIN BuildingAddress ON [WarehouseOrder].FacilityBuildingAddress = BuildingAddress.Id
			LEFT JOIN Contact AS SupplierContact ON [WarehouseOrder].SupplierContactId = SupplierContact.Id

			LEFT JOIN Customer AS DeliverToCustomer ON [WarehouseOrder].DeliverTo = DeliverToCustomer.Id

			LEFT JOIN  (SELECT Top(1) * FROM  CustomerAddress WHERE IsMain = 1) AS Supplier_Address ON Supplier_Address.Customer_Id = [WarehouseOrder].SupplierId

			WHERE [WarehouseOrder].Id != 0
				AND  (@ids = '''' OR ([WarehouseOrder].Id IN (SELECT value FROM OPENJSON(@ids))))
				AND (@status = '''' OR [WarehouseOrder].[Status] = @status)
				AND (@type = '''' OR [WarehouseOrder].[Type] = @type)
				AND (
				([WarehouseOrder].[Type] = ''transfer'' AND WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)) AND DestinationWarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
					OR
				([WarehouseOrder].[Type] <> ''transfer'' AND WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
				)
           -- Add additional fields as needed
    ) AS ResultsWithRowNumbers
	'+ @CommonSearchQuery +') AS ResultsWithRowNumbers_2
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    '

	EXEC sp_executesql @SqlQuery, N'@offset int, @limit int, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX),  @status varchar(50), @type varchar(50), @ids varchar(MAX), @warehouseIds varchar(MAX)',
                                    @offset, @limit, @search, @sortcolumn, @sortOrder,  @status, @type, @ids, @warehouseIds


    EXEC sp_recompile P_PaginateWarehouseOrders
END
GO

-- Total Proc
ALTER PROCEDURE [dbo].[P_GetWarehouseOrdersPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),  
	@status varchar(50),
	@type varchar(50),
	@ids varchar(MAX),
	@warehouseIds varchar(max)

AS
BEGIN


	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
	 SELECT count(*) 
		FROM  (SELECT *
			FROM (
        SELECT
			[WarehouseOrder].*,

			[User].Name as Responsible_Name,

			(Select 
				SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.UnitQty) * IIF(WarehouseOrderItem.Discounted is not null and WarehouseOrderItem.Discounted != 0, WarehouseOrderItem.Discounted, WarehouseOrderItem.CostPrice)) 
				FROM WarehouseOrderItem 
				where WarehouseOrderItem.OrderId = [WarehouseOrder].Id)  as WarehouseOrderTotalSum,

			-- Customer.Name as Supplier_Name,
			IIF([WarehouseOrder].Type = 'adjustment' OR [WarehouseOrder].Type = 'transfer', SourceWarehouse.Name, Customer.Name) as Supplier_Name,
			Customer.Language as Supplier_Language,
			Customer.Email as Supplier_Email,

			-- SourceWarehouse.Name as Warehouse_Name,
			IIF([WarehouseOrder].Type = 'transfer', DestinationWarehouse.Name, SourceWarehouse.Name) as Warehouse_Name,
			DestinationWarehouse.Name as Destination_Warehouse_Name,
	
			[Customer_Address].Address1 as Customer_Address,
			[Customer_Address].Address2 as Customer_Address2,
			[Customer_Address].PostCode as Customer_Postcode,
			[Customer_Address].City as Customer_City,
			[Customer_Address].Country as Customer_Country,

			[FA].Short_Name as FacilityAddress_ShortName,
			[FA].Address as FacilityAddress_Address,
			[FA].Zip as FacilityAddress_Zip,
			[FA].City as FacilityAddress_City,

			BuildingAddress.Address1 as FacilityBuildingAddress_Address,
			BuildingAddress.Address2 as FacilityBuildingAddress_Address2,
			BuildingAddress.PostCode as FacilityBuildingAddress_Postcode,
			BuildingAddress.City as FacilityBuildingAddress_City,
			BuildingAddress.Country as FacilityBuildingAddress_Country,

			DeliverToCustomer.Name as DeliverTo_Name,

			CONCAT(SupplierContact.FirstName, ' ', SupplierContact.LastName) as SupplierContactName,

			Supplier_Address.Address1 as Supplier_Address,
			Supplier_Address.Address2 as Supplier_Address2,
			Supplier_Address.PostCode as Supplier_PostCode,
			Supplier_Address.City as Supplier_City,
			Supplier_Address.Country as Supplier_Country

			FROM [WarehouseOrder]

			LEFT JOIN Customer ON [WarehouseOrder].SupplierId = Customer.Id
			LEFT JOIN [User] ON [WarehouseOrder].Responsible = [User].Id
			LEFT JOIN Warehouse as SourceWarehouse ON [WarehouseOrder].WarehouseId = SourceWarehouse.Id
			LEFT JOIN Warehouse as DestinationWarehouse ON [WarehouseOrder].DestinationWarehouseId = DestinationWarehouse.Id
			LEFT JOIN CustomerAddress as [Customer_Address] ON [WarehouseOrder].DeliveryAddress = [Customer_Address].Id
			LEFT JOIN Building as [FA] ON [WarehouseOrder].FacilityAddress = [FA].Id
			LEFT JOIN BuildingAddress ON [WarehouseOrder].FacilityBuildingAddress = BuildingAddress.Id
			LEFT JOIN Contact AS SupplierContact ON [WarehouseOrder].SupplierContactId = SupplierContact.Id

			LEFT JOIN Customer AS DeliverToCustomer ON [WarehouseOrder].DeliverTo = DeliverToCustomer.Id

			LEFT JOIN  (SELECT Top(1) * FROM  CustomerAddress WHERE IsMain = 1) AS Supplier_Address ON Supplier_Address.Customer_Id = [WarehouseOrder].SupplierId

			WHERE [WarehouseOrder].Id != 0
				AND  (@ids = '' OR ([WarehouseOrder].Id IN (SELECT value FROM OPENJSON(@ids))))
				AND (@status = '' OR [WarehouseOrder].[Status] = @status)
				AND (@type = '' OR [WarehouseOrder].[Type] = @type)
				AND (
				([WarehouseOrder].[Type] = 'transfer' AND WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)) AND DestinationWarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
					OR
				([WarehouseOrder].[Type] <> 'transfer' AND WarehouseId IN (SELECT value FROM OPENJSON(@warehouseIds)))
				)
           -- Add additional fields as needed
    ) 
	AS ResultsWithRowNumbers
	WHERE 
		(
		   Number LIKE '%'+@search+'%' 
			OR OrderDate LIKE '%'+@search+'%' 
			OR Estimated_Date LIKE '%'+@search+'%' 
			OR Confirmed_Date LIKE '%'+@search+'%' 
			OR Priority LIKE '%'+@search+'%' 
			OR Supplier_Name LIKE '%'+@search+'%'  
			OR Responsible_Name LIKE '%'+@search+'%'  
			OR Warehouse_Name LIKE '%'+@search+'%' 
			OR SalesReference LIKE '%'+@search+'%' 
			OR Labeled LIKE '%'+@search+'%' 
			OR FacilityAddress_ShortName LIKE '%'+@search+'%' 
			OR FacilityBuildingAddress_Address  LIKE '%'+@search+'%' 
			OR Internal_Comments  LIKE '%'+@search+'%' 
		)) AS ResultsWithRowNumbers_2
		
	EXEC sp_recompile P_GetWarehouseOrdersPaginationTotalCount

END
Go