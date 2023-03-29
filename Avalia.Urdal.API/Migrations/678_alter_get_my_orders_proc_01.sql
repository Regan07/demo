ALTER PROCEDURE [dbo].[P_GetMyOrdersIncludingCompletedOrders]
	-- Add the parameters for the stored procedure here
	@user_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS (
		SELECT 
	DISTINCT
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
	[Order].Tasks_Performed,
	[Order].ProjectLead_Id,
	CP.Name AS CustomerName,
	Responsible_Status,
	IIF((Select count(*) from OrderChecklist where Order_Id = [Order].Id AND ISNULL([OrderChecklist].Status, 0) != 2 AND Checklist_Template_Id IN (Select Id from CheckList where CheckList.MustCompleteToCloseOrderAndEnterHours = 1)) > 0, 1, 0)  As OrderHasIncompleteChecklists,
	(Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id) AS Participant_State
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	WHERE
		(@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
	 OR [Order].Responsible_Id = @user_id
	 OR [Order].ProjectLead_Id = @user_id)
	AND [Order].Status != 1
	)

	SELECT
	Records.Id,
	Records.CustomerId,
	Records.Number,
	Records.Name,
	Records.StartDate,
	Records.EndDate,
	Records.Category_Id,
	Records.Status,
	Records.Type_Id,
	Records.Responsible_Id,
	Records.Description,
	Records.Updated_On,
	Records.Updated_By,
	Records.SharePoint_Id,
	Records.SharePoint_Link,
	Records.Heading,
	Records.Participant,
	Records.Tasks_Performed,
	Records.ProjectLead_Id,
	Records.CustomerName,
	OrderStatusList.Name AS Status_Name,
	OrderStatusList.IsInternal AS Status_IsInternal,
	Records.OrderHasIncompleteChecklists,
	IIF(Records.Participant_State = 3 OR Records.Participant_State = 4 OR Records.Participant_State = 5, 1, 
		IIF((select JSON_VALUE (Records.Responsible_Status, '$.state') ) = 3
			OR (select JSON_VALUE (Records.Responsible_Status, '$.state') ) = 4
			OR (select JSON_VALUE (Records.Responsible_Status, '$.state') ) = 5, 1,
			IIF(Records.Status = 3 OR Records.Status = 4 OR Records.Status = 5, 1, 0))) AS IsCompleted
	FROM 
	Records
	LEFT JOIN [dbo].[OrderStatusList] ON OrderStatusList.Status = Records.Status
END