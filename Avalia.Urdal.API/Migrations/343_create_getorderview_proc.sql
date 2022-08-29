CREATE PROCEDURE P_GetOrderDetailView
	-- Add the parameters for the stored procedure here
	@id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	*,
	[Customer].Name as CustomerName,
	CONCAT([Contact].FirstName, ' ', [Contact].LastName) as ContactName,
	CONCAT([CustomerAddress].Address1, ' ', [CustomerAddress].Address2, ' ', [CustomerAddress].City, ' ', [CustomerAddress].PostCode) as DeliveryAddressValue,
	InvCus.Name as InvoiceToName,
	OrderCategory.Name as CategoryName,
	OrderType.Name as TypeName,
	OrderStatusList.Name as StatusName
	FROM [Order]
	LEFT JOIN [Customer] On Customer.Id = [Order].CustomerId
	LEFT JOIN [Contact] on Contact.Id = [Order].Contact_Id
	LEFT JOIN [CustomerAddress] on CustomerAddress.Id =  [Order].DeliveryAddress
	LEFT JOIN [Customer] InvCus On InvCus.Id = [Order].InvoiceTo
	LEFT JOIN OrderCategory ON OrderCategory.Id = [Order].Category_Id
	LEFT JOIN OrderType ON OrderType.Id = [Order].Type_Id
	LEFT JOIN OrderStatusList ON OrderStatusList.Id = [Order].Status
	WHERE [Order].Id = @id

END
GO