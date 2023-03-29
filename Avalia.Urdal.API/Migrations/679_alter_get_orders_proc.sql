ALTER PROCEDURE [dbo].[P_GetOrders]
	-- Add the parameters for the stored procedure here
	@status int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	[Order].Id,
	[Order].CustomerId,
	[Order].Number,
	[Order].Name,
	[Order].StartDate,
	[Order].EndDate,
	[Order].Category_Id,
	[Order].Status,
	[Order].Type_Id,
	[Order].Responsible_Id,
	[Order].Description,
	[Order].Updated_On,
	[Order].Updated_By,
	[Order].SharePoint_Id,
	[Order].SharePoint_Link,
	[Order].Heading,
	[Order].Participant,
	[Order].ProjectLead_Id,
	[Order].Tasks_Performed,
	OrderStatusList.Name AS Status_Name,
	OrderStatusList.IsInternal AS Status_IsInternal,
	CP.Name AS CustomerName,
	IIF((Select count(*) from OrderChecklist where Order_Id = [Order].Id AND ISNULL([OrderChecklist].Status, 0) != 2 AND Checklist_Template_Id IN (Select Id from CheckList where CheckList.MustCompleteToCloseOrderAndEnterHours = 1)) > 0, 1, 0)  As OrderHasIncompleteChecklists
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	LEFT JOIN [dbo].[OrderStatusList] ON OrderStatusList.Status = [Order].Status
	Where
	[Order].Status = @status
END