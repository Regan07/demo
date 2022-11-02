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
	CONCAT([Contact].FirstName, ' ', [Contact].LastName) as ContactName,
	[Contact].Email as ContactEmail,
	CONCAT([CustomerAddress].Address1, ' ', [CustomerAddress].Address2, ' ', [CustomerAddress].City, ' ', [CustomerAddress].PostCode) as DeliveryAddressValue,
	CONCAT([PA].Address1, ' ', [PA].Address2, ' ', [PA].City, ' ', [PA].PostCode) as ProjectAddressValue,
	InvCus.Name as InvoiceToName,
	OrderCategory.Name as CategoryName,
	OrderType.Name as TypeName,
	OrderStatusList.Name as StatusName,
	OrderStandard.Name as StandardName,
	ChecklistDefault.Name as ChecklistDefaultName,
	Project.Number as ProjectNumber,
	Project.Name as ProjectName,
	MainOrder.Number as MainOrderNumber,
	MainOrder.Name as MainOrderName,
	CreatedBy.Name as CreatedByName,
	CreatedBy.Initial as CreatedByInitial,
	CompletedBy.Name as CompletedByName,
	CompletedBy.Initial as CompletedByInitial,
	Offer.Number as OfferNumber,
	Offer.Name as OfferName
	FROM [Order]
	LEFT JOIN [Customer] On Customer.Id = [Order].CustomerId
	LEFT JOIN [Contact] on Contact.Id = [Order].Contact_Id
	LEFT JOIN [CustomerAddress] on CustomerAddress.Id =  [Order].DeliveryAddress
	LEFT JOIN [CustomerAddress] AS PA on PA.Id =  [Order].ProjectAddressId
	LEFT JOIN [Customer] InvCus On InvCus.Id = [Order].InvoiceTo
	LEFT JOIN OrderCategory ON OrderCategory.Id = [Order].Category_Id
	LEFT JOIN OrderType ON OrderType.Id = [Order].Type_Id
	LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
	LEFT JOIN OrderStandard ON OrderStandard.Id = [Order].Standard_Id
	LEFT JOIN ChecklistDefault ON ChecklistDefault.Id = [Order].ChecklistDefaultId
	LEFT JOIN Project ON Project.Id = [Order].Project_Id
	LEFT JOIN [Order] MainOrder On MainOrder.Id = [Order].Main_Order_Id
	LEFT JOIN [User] CreatedBy on CreatedBy.Id = [Order].Created_By
	LEFT JOIN [User] CompletedBy on CompletedBy.Id = [Order].CompletedBy
	LEFT JOIN Offer ON Offer.Id = [Order].OfferId
	WHERE [Order].Id = @id

END