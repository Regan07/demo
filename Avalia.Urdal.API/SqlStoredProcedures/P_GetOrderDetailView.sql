CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderDetailView]
	-- Add the parameters for the stored procedure here
	@id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
		OrderResult.*,
		[Customer].Name as CustomerName,
		[Customer].Language as CustomerLanguage,
		[Customer].Custom_Number as Customer_Custom_Number,
		[Customer].IsSupplier as Customer_IsSupplier,
		[Customer].OrganizationNumber as CustomerOrganizationNumber,

		CustomerSaleType.SetSalePriceFromCostPrice as SetSalePriceFromCostOnCustomer,

		CONCAT([Contact].FirstName, ' ', [Contact].LastName) as ContactName,
		[Contact].MobilePhone as ContactPhone,
		[Contact].Phone_Dialcode as ContactPhone_Dialcode,
		[Contact].Email as ContactEmail,

		[CA].Address1 as DeliveryAddress_Address1,
		[CA].Address2 as DeliveryAddress_Address2,
		[CA].City as DeliveryAddress_City,
		[CA].Country as DeliveryAddress_Country,
		[CA].PostCode as DeliveryAddress_PostCode,

		[PA].Address1 as ProjectAddress_Address1,
		[PA].Address2 as ProjectAddress_Address2,
		[PA].City as ProjectAddress_City,
		[PA].Country as ProjectAddress_Country,
		[PA].PostCode as ProjectAddress_PostCode,

		InvCus.Name as InvoiceToName,
		InvCus.Custom_Number as InvoiceTo_Custom_Number,
		InvCus.OrganizationNumber as InvoiceTo_OrganizationNumber,
		OrderCategory.Name as CategoryName,

		OrderType.Name as TypeName,
		OrderType.DefaultHours as TypeDefaultHours,
		OrderType.IsRental as TypeIsRental,
		OrderType.SetEndDateAsEmpty as Type_SetEndDateAsEmpty,
		OrderType.AvailableOrderTabs as TypeAvailableOrderTabs,
		OrderType.AvailableOrderPanels as TypeAvailableOrderPanels,
	
		OrderStatusList.Name as StatusName,
		OrderStatusList.Color as StatusColor,
		OrderStatusList.IsClosed as Status_IsClosed,
		OrderStatusList.IsLocked as Status_IsLocked,
		OrderStatusList.IsInternal as Status_IsInternal,
		OrderStatusList.RestrictEditing as Status_RestrictEditing,
		OrderStatusList.RestrictInvoiceCreation as Status_RestrictInvoiceCreation,

		OrderStandard.Name as StandardName,
		ChecklistDefault.Name as ChecklistDefaultName,
		Project.Number as ProjectNumber,
		Project.Name as ProjectName,
		--MainOrder.Number as MainOrderNumber,
		--MainOrder.Name as MainOrderName,
		CreatedBy.Name as CreatedByName,
		CreatedBy.Initial as CreatedByInitial,
		CompletedBy.Name as CompletedByName,
		CompletedBy.Initial as CompletedByInitial,
		ChildOffer.Number as Child_OfferNumber,
		ChildOffer.Name as Child_OfferName,
		ParentOffer.Number as Parent_OfferNumber,
		ParentOffer.Name as Parent_OfferName,
		-- Equipment details
		[Equipment].Id as EquipmentId,
		[Equipment].Number as EquipmentNumber,
		[Equipment].Serial_Number as EquipmentSerialNumber,
		[Equipment].Pnr as EquipmentPnr,
		[Equipment].Machine as EquipmentMachine,
		EF.Name as EquipmentFabricateName,
		EM.Name as EquipmentModelName,
		EquipmentList.EquipmentSerialNumbers as EquipmentSerialNumbersList,
		-- 
		(Select TOP 1 ErrorMessage from OutlookSyncErrorLog Where RecordId = OrderResult.Id AND ModuleId = 1) As Outlook_SyncErrorLog,
		-- RestCreatedFrom references
		RestCreatedFromOrder.Id as RestCreatedFrom_Id,
		RestCreatedFromOrder.Number as RestCreatedFrom_Number,
		IIF((SELECT TOP(1) Id From FirstPageTemplate WHERE FirstPageTemplate.Can_Download_As_Order_Detail_Report = 1) is not null, 1, 0) As OrderDetailReportExists
		from 
	( Select
	[Order].*,
		IIF((ISJSON([Order].Main_Order_Id) = 1), 
			(SELECT [Order].Id, [Order].Number, [Order].Name
			FROM OPENJSON([Order].Main_Order_Id) AS mo
			JOIN [Order] ON [Order].Id = mo.value
			FOR JSON PATH)
		, NULL) AS MainOrderDetails
	From [Order] 
	WHERE [Order].Id = @id) As OrderResult
	LEFT JOIN [Customer] On Customer.Id = OrderResult.CustomerId
	LEFT JOIN [Customer] PriceCustomer On PriceCustomer.Id = ISNULL(NULLIF(OrderResult.PriceFromByCustomerId, 0), OrderResult.CustomerId)
	LEFT JOIN [Contact] on Contact.Id = OrderResult.Contact_Id
	LEFT JOIN [CustomerAddress] AS CA on CA.Id =  OrderResult.DeliveryAddress
	LEFT JOIN [CustomerAddress] AS PA on PA.Id =  OrderResult.ProjectAddressId
	LEFT JOIN [Customer] InvCus On InvCus.Id = OrderResult.InvoiceTo
	LEFT JOIN [CustomerSaleType] CustomerSaleType On CustomerSaleType.Id = PriceCustomer.SaleTypeId
	LEFT JOIN OrderCategory ON OrderCategory.Id = OrderResult.Category_Id
	LEFT JOIN OrderType ON OrderType.Id = OrderResult.Type_Id
	LEFT JOIN OrderStatusList ON OrderStatusList.Status = OrderResult.Status
	LEFT JOIN OrderStandard ON OrderStandard.Id = OrderResult.Standard_Id
	LEFT JOIN ChecklistDefault ON ChecklistDefault.Id = OrderResult.ChecklistDefaultId
	LEFT JOIN Project ON Project.Id = OrderResult.Project_Id
	-- LEFT JOIN OrderResult MainOrder On MainOrder.Id = OrderResult.Main_Order_Id
	LEFT JOIN OutlookSyncErrorLog ON OutlookSyncErrorLog.RecordId = OrderResult.ParentOfferId
	LEFT JOIN [User] CreatedBy on CreatedBy.Id = OrderResult.Created_By
	LEFT JOIN [User] CompletedBy on CompletedBy.Id = OrderResult.CompletedBy
	LEFT JOIN Offer AS ChildOffer ON ChildOffer.Id = OrderResult.ChildOfferId
	LEFT JOIN Offer AS ParentOffer ON ParentOffer.Id = OrderResult.ParentOfferId
	LEFT JOIN [Order] AS RestCreatedFromOrder ON RestCreatedFromOrder.Id = OrderResult.RestCreatedFrom
	LEFT JOIN [Equipment] ON (SELECT TOP(1) Equipment_Id From OrderEquipment WHERE OrderEquipment.Order_Id = OrderResult.Id) = [Equipment].Id
	LEFT JOIN EquipmentFabricate EF ON EF.Id = [Equipment].Fabricate_Id
	LEFT JOIN EquipmentModel EM ON EM.Id = [Equipment].Model_Id
	LEFT JOIN (
		SELECT 
			OrderEquipment.Order_Id, 
			STRING_AGG(NULLIF(Equipment.Serial_Number, ''), ' - ') AS EquipmentSerialNumbers
		FROM 
			OrderEquipment
		INNER JOIN 
			Equipment ON OrderEquipment.Equipment_Id = Equipment.Id
		GROUP BY 
			OrderEquipment.Order_Id
	) AS EquipmentList ON EquipmentList.Order_Id = OrderResult.Id;


EXEC sp_recompile P_GetOrderDetailView
END