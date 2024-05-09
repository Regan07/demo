ALTER TABLE OrderType
	ADD AvailableOrderPanels varchar(MAX);

GO

ALTER TABLE [SystemConfiguration]
	ADD OrderCompleteOnResponsibleCompletion bit NOT NULL default(0);

GO

UPDATE OrderType set AvailableOrderPanels = '["advanced_resource_calendar", "budget_and_notifications", "pricing_options", "balances", "terms", "history"]';

GO

ALTER PROCEDURE [dbo].[P_GetOrderDetailView]
	-- Add the parameters for the stored procedure here
	@id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	[Order].*,
	[Customer].Name as CustomerName,
	[Customer].Language as CustomerLanguage,
	[Customer].Custom_Number as Customer_Custom_Number,
	[Customer].OrganizationNumber as CustomerOrganizationNumber,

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
	OrderCategory.Name as CategoryName,

	OrderType.Name as TypeName,
	OrderType.DefaultHours as TypeDefaultHours,
	OrderType.IsRental as TypeIsRental,
	OrderType.AvailableOrderTabs as TypeAvailableOrderTabs,
	OrderType.AvailableOrderPanels as TypeAvailableOrderPanels,
	
	OrderStatusList.Name as StatusName,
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
	[Equipment].Number as EquipmentNumber,
	[Equipment].Pnr as EquipmentPnr,
	IIF((SELECT TOP(1) Id From FirstPageTemplate WHERE FirstPageTemplate.Can_Download_As_Order_Detail_Report = 1) is not null, 1, 0) As OrderDetailReportExists,
	IIF((ISJSON([Order].Main_Order_Id) = 1), 
        (SELECT [Order].Id, [Order].Number, [Order].Name
        FROM OPENJSON([Order].Main_Order_Id) AS mo
        JOIN [Order] ON [Order].Id = mo.value
		FOR JSON PATH)
    , NULL) AS MainOrderDetails
	FROM [Order]
	LEFT JOIN [Customer] On Customer.Id = [Order].CustomerId
	LEFT JOIN [Contact] on Contact.Id = [Order].Contact_Id
	LEFT JOIN [CustomerAddress] AS CA on CA.Id =  [Order].DeliveryAddress
	LEFT JOIN [CustomerAddress] AS PA on PA.Id =  [Order].ProjectAddressId
	LEFT JOIN [Customer] InvCus On InvCus.Id = [Order].InvoiceTo
	LEFT JOIN OrderCategory ON OrderCategory.Id = [Order].Category_Id
	LEFT JOIN OrderType ON OrderType.Id = [Order].Type_Id
	LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
	LEFT JOIN OrderStandard ON OrderStandard.Id = [Order].Standard_Id
	LEFT JOIN ChecklistDefault ON ChecklistDefault.Id = [Order].ChecklistDefaultId
	LEFT JOIN Project ON Project.Id = [Order].Project_Id
	-- LEFT JOIN [Order] MainOrder On MainOrder.Id = [Order].Main_Order_Id
	LEFT JOIN [User] CreatedBy on CreatedBy.Id = [Order].Created_By
	LEFT JOIN [User] CompletedBy on CompletedBy.Id = [Order].CompletedBy
	LEFT JOIN Offer AS ChildOffer ON ChildOffer.Id = [Order].ChildOfferId
	LEFT JOIN Offer AS ParentOffer ON ParentOffer.Id = [Order].ParentOfferId
	LEFT JOIN [Equipment] ON (SELECT TOP(1) Equipment_Id From OrderEquipment WHERE OrderEquipment.Order_Id = [Order].Id) = [Equipment].Id
	WHERE [Order].Id = @id


EXEC sp_recompile P_GetOrderDetailView
END