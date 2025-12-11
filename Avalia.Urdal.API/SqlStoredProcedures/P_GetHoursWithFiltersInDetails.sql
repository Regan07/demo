CREATE OR ALTER PROCEDURE [dbo].[P_GetHoursWithFiltersInDetails]
    -- Add the parameters for the stored procedure here  
    @type varchar(15),  
    @state varchar(MAX),  
    @fromdate varchar(50),  
    @tilldate varchar(50),  
    @orders varchar(MAX),  
    @workTypes varchar(MAX), 
    @absenceTypes varchar(MAX),
    @employees varchar(MAX)  
AS  
BEGIN  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
        SELECT   
        Hour.Id,  
        Hour.Type,  
        Hour.Order_Id,  
        Hour.User_Id,  
        Hour.Work_Id,  
        Hour.State,  
        Hour.Comments,  
        Hour.Start_Date,  
        Hour.End_Date,  
        Hour.Amount,  
        Hour.Break_Hr,  
        Hour.Created_At,  
        Hour.Updated_At,  
        Hour.Not_Approved_Comment,  
        Hour.Parent_Id,  
        Hour.ExternalSystem_Id,  
        Hour.AbsenceType_Id,
		Hour.IsAddedToOverview,
		Hour.Invoice_Id,  
		Hour.To_Invoice,  
		Hour.InvoiceSetAt,  
		Hour.InvoiceSetBy,  
		Hour.Updated_By,  
		Hour.CreatedBy,  
		Hour.Approved_By,  
		Hour.Approved_At,  
		Hour.Salary_Hours_State,
		Hour.HourAdditions,
        Hour.AddToFixedPriceRow,
        Hour.StoppedBySystem,
		IIF((Select count(*) from OrderChecklist where Order_Id = [Hour].Order_Id AND ISNULL([OrderChecklist].Status, 0) != 2 AND Checklist_Template_Id IN (Select Id from CheckList where CheckList.MustCompleteToCloseOrderAndEnterHours = 1)) > 0, 1, 0)  As OrderHasIncompleteChecklists
        FROM Hour  
        WHERE  
        ((Hour.Start_Date >= CONVERT(DATETIME, @fromdate, 102) AND Hour.Start_Date <= CONVERT(DATETIME, @tilldate, 102))
		OR (Hour.End_Date >= CONVERT(DATETIME, @fromdate, 102) AND Hour.End_Date <= CONVERT(DATETIME, @tilldate, 102))
		OR (CONVERT(DATETIME, @fromdate, 102) >= Hour.Start_Date AND CONVERT(DATETIME, @fromdate, 102) <= Hour.End_Date)
		OR (CONVERT(DATETIME, @tilldate, 102) >= Hour.Start_Date AND CONVERT(DATETIME, @tilldate, 102) <= Hour.End_Date)
        )
		AND (@type = '' OR @type = Hour.Type) 
		AND (@state = '' OR (Hour.State IN (SELECT value FROM OPENJSON(@state))))
		AND (@workTypes = '' OR (Hour.Work_Id IN (SELECT value FROM OPENJSON(@workTypes))))
		AND (@absenceTypes = '' OR (Hour.AbsenceType_Id IN (SELECT value FROM OPENJSON(@absenceTypes))))
		AND (@orders = '' OR (Hour.Order_Id IN (SELECT value FROM OPENJSON(@orders))))
		AND (@employees = '' OR (Hour.User_Id IN (SELECT value FROM OPENJSON(@employees))))
    )  
  
    SELECT   
    Records.Id,  
    Records.Type,  
    User_Id,  
    Work_Id,  
    Records.State,  
    Comments,  
    Records.Start_Date,  
    Records.End_Date,  
    Amount,  
    Break_Hr, 
	HourAdditions,
	IsAddedToOverview,
    Records.Created_At,  
    Records.Updated_At,  
    Not_Approved_Comment,  
    Records.Parent_Id,  
    Records.ExternalSystem_Id,  
    Records.AbsenceType_Id,  
	Records.Invoice_Id,  
	To_Invoice,  
    [Order].Id AS Order_Id,  
	[Order].ProjectLead_Id AS ProjectLead_Id,  
	[Order].Number AS OrderNumber,  
    [Order].Name AS OrderName,  
	[Order].Description AS OrderDescription,  
    [Order].Status AS OrderStatus,
    [OrderStatusList].IsLocked AS OrderStatus_IsLocked,
    WorkType.Name AS WorkTypeName,  
	WorkType.Number as WorkTypeNumber,  
	WorkType.IsOvertime,   
    AbsenceType.Name AS AbsenceTypeName,  
    [dbo].[User].Name AS EmployeeName,  
	Customer.Name AS CustomerName,  
    Customer.Id AS CustomerId,  
	Records.InvoiceSetAt,  
	Records.InvoiceSetBy,  
	InvoiceUser.Name as InvoiceSetByName,  
	InvoiceUser.Initial AS InvoiceSetByInitial,  
	CreatedByUser.Initial AS CreatedByInitial,  
	UpdatedByUser.Initial AS UpdatedByInitial,  
	Records.Updated_By,  
	Records.CreatedBy,  
	Records.Salary_Hours_State,
	Records.Approved_At,  
	UserRole.[Name] as Emp_Role,    
	[Project].Id as OrderProjectId,
	[Project].Name as OrderProjectName,
	[Project].Number as OrderProjectNumber,
	ApprovedByUser.[Name] as ApprovedByName,  
    CASE   
        WHEN Records.State = 'not_delivered' THEN 'Ikke levert'  
        WHEN Records.State = 'delivered' THEN 'levert'  
        WHEN Records.State = 'not_approved' THEN 'Ikke godkjent'  
        WHEN Records.State = 'approved' THEN 'Godkjent'  
    END AS State_Name,
	Records.OrderHasIncompleteChecklists,
    Records.AddToFixedPriceRow,
    Records.StoppedBySystem
    From  
    Records  
	LEFT JOIN [Order] ON Records.Order_Id = [Order].Id  
	LEFT JOIN [OrderStatusList] ON [OrderStatusList].Status = [Order].Status  
	LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId  
	LEFT JOIN [Project] ON Project.Id = [Order].Project_Id  
	LEFT JOIN AbsenceType ON Records.AbsenceType_Id = AbsenceType.Id  
	LEFT JOIN WorkType ON Records.Work_Id = WorkType.Id  
	LEFT JOIN [dbo].[User] ON Records.User_Id = [dbo].[User].Id  
	LEFT JOIN [User] InvoiceUser ON Records.InvoiceSetBy = InvoiceUser.Id  
	LEFT JOIN [User] CreatedByUser ON Records.CreatedBy = CreatedByUser.Id  
	LEFT JOIN [User] UpdatedByUser On Records.Updated_By = UpdatedByUser.Id  
	LEFT JOIN [User] ApprovedByUser On Records.Approved_By = ApprovedByUser.Id  
	LEFT JOIN [UserRole] UserRole On UserRole.Id = [dbo].[User].Role_Id   
	Order by Records.Start_Date 

EXEC sp_recompile P_GetHoursWithFiltersInDetails

END