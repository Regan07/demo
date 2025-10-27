CREATE OR ALTER   PROCEDURE [dbo].[P_GetMyOrdersWithGlobalState]
	-- Add the parameters for the stored procedure here
	@user_id int,
	@search varchar(255),
	@limit int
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
	[Order].StartAt,
	[Order].EndAt,
	OrderStatusList.Name AS Status_Name,
	OrderStatusList.Color AS Status_Color,
	OrderStatusList.IsClosed AS Status_IsClosed,
	OrderStatusList.IsLocked AS Status_IsLocked,
	CP.Name AS CustomerName,
	Responsible_Status,
	IIF((Select count(*) from OrderChecklist where Order_Id = [Order].Id AND ISNULL([OrderChecklist].Status, 0) != 2 AND Checklist_Template_Id IN (Select Id from CheckList where CheckList.MustCompleteToCloseOrderAndEnterHours = 1)) > 0, 1, 0)  As OrderHasIncompleteChecklists,
	(Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id) AS Participant_State
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
	WHERE
	@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
	OR
	[Order].Responsible_Id = @user_id
	OR
	[Order].ProjectLead_Id = @user_id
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
	Records.Status_Name,
	Records.Status_Color,
	Records.OrderHasIncompleteChecklists,
	Records.Status_IsLocked,
	Records.StartAt,
	Records.EndAt
	FROM 
	Records
	WHERE 
	(Records.Status_IsClosed is null Or Records.Status_IsClosed = 0)
	AND (Records.Status_IsLocked is null OR Records.Status_IsLocked = 0)
	AND (Records.Number LIKE '%'+@search+'%' OR Records.[Name] LIKE '%'+@search+'%')
	order by Number ASC
	OFFSET 0 ROWS
	FETCH NEXT @limit ROWS ONLY
END