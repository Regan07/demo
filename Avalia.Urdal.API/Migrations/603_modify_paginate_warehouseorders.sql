ALTER PROCEDURE [dbo].[P_PaginateWarehouseOrders]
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
	[WarehouseOrder].Estimated_Date,
	[WarehouseOrder].Confirmed_Date,
	[WarehouseOrder].SalesReference,
	[WarehouseOrder].SharePoint_Id,
	[WarehouseOrder].DeliverTo,
	[WarehouseOrder].DeliveryAddress,
	[WarehouseOrder].FacilityAddress,
	[WarehouseOrder].Responsible,
	[WarehouseOrder].Internal_Comments,
	[User].Name as Responsible_Name,
	[WarehouseOrder].WarehouseId as WarehouseId,
	[WarehouseOrder].DestinationWarehouseId as DestinationWarehouseId,
	(Select SUM((WarehouseOrderItem.Qty * WarehouseOrderItem.UnitQty) * IIF(WarehouseOrderItem.Discounted is not null and WarehouseOrderItem.Discounted != 0, WarehouseOrderItem.Discounted, WarehouseOrderItem.CostPrice)) 
						FROM WarehouseOrderItem where WarehouseOrderItem.OrderId = [WarehouseOrder].Id) as WarehouseOrderTotalSum,
	IIF(@status is NULL, [WarehouseOrder].Status, @status) As Status_Filter,
	IIF(@type is NULL, [WarehouseOrder].Type, @type) As Type_Filter,
	-- IIF(@ids = '', '', [WarehouseOrder].Id) AS IdFilter,
	Customer.Name as Supplier_Name,
	Customer.Email as Supplier_Email,
	Customer.Language as Supplier_Language,
	SourceWarehouse.Name as Warehouse_Name,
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

	[WarehouseOrder].FacilityBuildingAddress,
	[WarehouseOrder].Labeled,
	BuildingAddress.Address1 as FacilityBuildingAddress_Address,
	BuildingAddress.Address2 as FacilityBuildingAddress_Address2,
	BuildingAddress.PostCode as FacilityBuildingAddress_Postcode,
	BuildingAddress.City as FacilityBuildingAddress_City,
	BuildingAddress.Country as FacilityBuildingAddress_Country,

	( Select TOP(1) Customer.Name FROM Customer where Customer.Id = [WarehouseOrder].DeliverTo) as DeliverTo_Name,
	( Select TOP(1) CONCAT(Contact.FirstName, ' ', Contact.LastName) as Name FROM Contact where Contact.Id = [WarehouseOrder].SupplierContactId) as SupplierContactName,

	( Select TOP(1) CustomerAddress.Address1 FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsMain = 1) as Supplier_Address,
	( Select TOP(1) CustomerAddress.Address2 FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsMain = 1) as Supplier_Address2,
	( Select TOP(1) CustomerAddress.PostCode FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsMain = 1) as Supplier_PostCode,
	( Select TOP(1) CustomerAddress.City FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsMain = 1) as Supplier_City,
	( Select TOP(1) CustomerAddress.Country FROM CustomerAddress where CustomerAddress.Customer_Id = Customer.Id AND CustomerAddress.IsMain = 1) as Supplier_Country

	FROM [WarehouseOrder]
    RIGHT JOIN @TypeArray On ([@TypeArray].id = '') OR [@TypeArray].id = [WarehouseOrder].Id
	LEFT JOIN Customer ON [WarehouseOrder].SupplierId = Customer.Id
	LEFT JOIN [User] ON [WarehouseOrder].Responsible = [User].Id
	LEFT JOIN Warehouse as SourceWarehouse ON [WarehouseOrder].WarehouseId = SourceWarehouse.Id
	LEFT JOIN Warehouse as DestinationWarehouse ON [WarehouseOrder].DestinationWarehouseId = DestinationWarehouse.Id
	LEFT JOIN CustomerAddress as [Customer_Address] ON [WarehouseOrder].DeliveryAddress = [Customer_Address].Id
	LEFT JOIN Building as [FA] ON [WarehouseOrder].FacilityAddress = [FA].Id
	LEFT JOIN BuildingAddress ON [WarehouseOrder].FacilityBuildingAddress = BuildingAddress.Id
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
	SalesReference,
	Labeled,
	Responsible,
	Responsible_Name,
	WarehouseId,
	DestinationWarehouseId,
	Internal_Comments,
	DeliverTo,
	DeliveryAddress,
	FacilityAddress,
	DeliverTo_Name,
	Customer_Address,
	Customer_Address2,
	Customer_City,
	Customer_Country,
	Customer_Postcode,
	Supplier_Email,
	Supplier_Language,
	Supplier_Address,
	Supplier_Address2,
	Supplier_PostCode,
	Supplier_City,
	Supplier_Country,
	SupplierContactName,
	FacilityAddress_ShortName,
	FacilityAddress_Address,
	FacilityAddress_Zip,
	FacilityAddress_City,
	WarehouseOrderTotalSum,

	FacilityBuildingAddress,
	FacilityBuildingAddress_Address,
	FacilityBuildingAddress_Address2,
	FacilityBuildingAddress_Postcode,
	FacilityBuildingAddress_City,
	FacilityBuildingAddress_Country,
	IIF(Type = 'adjustment' OR Type = 'transfer', Warehouse_Name, Supplier_Name) as Supplier_Name,
	IIF(Type = 'transfer', Destination_Warehouse_Name, Warehouse_Name) as Warehouse_Name
	FROM Records)

	Select 
	Id,
	Labeled,
	Number,
	OrderDate,
	Estimated_Date,
	Confirmed_Date,
	Priority,
	Status,
	Type,
	Comments,
	SalesReference,
	Responsible,
	Responsible_Name,
	WarehouseId,
	DestinationWarehouseId,
	Internal_Comments,
	DeliverTo,
	DeliveryAddress,
	FacilityAddress,
	DeliverTo_Name,
	Customer_Address,
	Customer_Address2,
	Customer_City,
	Customer_Country,
	Customer_Postcode,
	Supplier_Email,
	Supplier_Language,
	Supplier_Address,
	Supplier_Address2,
	Supplier_PostCode,
	Supplier_City,
	Supplier_Country,
	Supplier_Name,
	Warehouse_Name,
	SharePoint_Id,
	SupplierContactName,
	FacilityAddress_ShortName,
	FacilityAddress_Address,
	FacilityAddress_Zip,
	FacilityAddress_City,
	WarehouseOrderTotalSum,

	FacilityBuildingAddress,
	FacilityBuildingAddress_Address,
	FacilityBuildingAddress_Address2,
	FacilityBuildingAddress_Postcode,
	FacilityBuildingAddress_City,
	FacilityBuildingAddress_Country,

	count(Id) over() as Total
 	FROM Records
	WHERE 
	(Status_Filter = Status AND Type_Filter = Type)
	AND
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
	)
	ORDER BY
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'orderdate' AND @order = 0 THEN OrderDate END ASC,
	CASE WHEN @sortcolumn = 'orderdate' AND @order = 1 THEN OrderDate END DESC,
	CASE WHEN @sortcolumn = 'estimated_date' AND @order = 0 THEN Estimated_Date END ASC,
	CASE WHEN @sortcolumn = 'estimated_date' AND @order = 1 THEN Estimated_Date END DESC,
	CASE WHEN @sortcolumn = 'confirmed_date' AND @order = 0 THEN Confirmed_Date END ASC,
	CASE WHEN @sortcolumn = 'confirmed_date' AND @order = 1 THEN Confirmed_Date END DESC,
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
	CASE WHEN @sortcolumn = 'responsible' AND @order = 0 THEN Responsible_Name END ASC,
	CASE WHEN @sortcolumn = 'responsible' AND @order = 1 THEN Responsible_Name END DESC,
	CASE WHEN @sortcolumn = 'labeled' AND @order = 0 THEN Labeled END ASC,
	CASE WHEN @sortcolumn = 'labeled' AND @order = 1 THEN Labeled END DESC,
	CASE WHEN @sortcolumn = 'salesreference' AND @order = 0 THEN Responsible_Name END ASC,
	CASE WHEN @sortcolumn = 'salesreference' AND @order = 1 THEN Responsible_Name END DESC,
	CASE WHEN @sortcolumn = 'internal_comments' AND @order = 0 THEN Responsible_Name END ASC,
	CASE WHEN @sortcolumn = 'internal_comments' AND @order = 1 THEN Responsible_Name END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END