GO
ALTER PROCEDURE [dbo].[P_GetHoursWithFiltersForReport]
    -- Add the parameters for the stored procedure here
    @type varchar(15),
    @state varchar(20),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @orders varchar(MAX),
	@customers varchar(MAX),
    @employees varchar(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT 
        Hour.Id,
        Hour.Type,
        Hour.User_Id,
        Hour.Work_Id,
        Hour.State,
        Hour.Comments,
        Hour.Start_Date,
        Hour.End_Date,
       (Hour.Amount- IIF(Hour.Break_Hr is null, 0, Hour.Break_Hr)) as Amount, 
        Hour.Break_Hr,
        Hour.Created_At,
        Hour.Updated_At,
        Hour.Not_Approved_Comment,
        Hour.Parent_Id,
        Hour.ExternalSystem_Id,
        Hour.AbsenceType_Id,
		Hour.Invoice_Id,
		Hour.To_Invoice,
		Hour.InvoiceSetAt,
		Hour.InvoiceSetBy,
		[Order].Id AS Order_Id,
		[Order].Number AS OrderNumber,
		[Order].Name AS OrderName,
		[Order].Description AS OrderDescription,
		[Order].SharePoint_Id as SharePoint_Id,
		[Order].Responsible_Id,
		[Order].Participant, 
		[Order].ProjectLead_Id,
		[Order].Status,
		Hour.Updated_By,
		Hour.CreatedBy,
        IIF(@type = '', @type, Hour.Type) AS TypeFilter,
        IIF(@state = '', @state, Hour.State) AS StateFilter,
        IIF(@orders = '', 0, Hour.Order_Id) AS OrderFilter,
        IIF(@employees = '', 0, Hour.User_Id) AS EmployeeFilter,
		IIF(@customers = '', 0, [Order].CustomerId) AS CustomerFilter
        FROM Hour
		LEFT JOIN [Order] ON Hour.Order_Id = [Order].Id
		LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
        WHERE
        (Hour.Start_Date >= CONVERT(DATETIME, @fromdate, 102)
        AND Hour.End_Date <= CONVERT(DATETIME, @tilldate, 102))
    )

    SELECT 
    Records.Id,
    Records.Type,
    User_Id,
	Work_Id,
    State,
    Comments,
    Records.Start_Date,
    Records.End_Date,
    Amount,
    Break_Hr,
    Records.Created_At,
    Records.Updated_At,
    Not_Approved_Comment,
    Records.Parent_Id,
    Records.ExternalSystem_Id,
    Records.AbsenceType_Id,
	Records.Invoice_Id,
	Records.To_Invoice,
	Records.Order_Id,
	Records.OrderNumber,
    Records.OrderName,
    Records.OrderDescription,
	Records.SharePoint_Id as SharePoint_Id,
	Records.Responsible_Id,
	Records.Participant, 
	Records.ProjectLead_Id,
	Records.Status,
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
	Records.CreatedBy,
	Records.Updated_By,
    CASE 
        WHEN State = 'not_delivered' THEN 'Ikke levert'
        WHEN State = 'delivered' THEN 'levert'
        WHEN State = 'not_approved' THEN 'Ikke godkjent'
        WHEN State = 'approved' THEN 'Godkjent'
    END AS State_Name
    From
    Records
    LEFT JOIN [Order] ON Records.Order_Id = [Order].Id
	LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
    LEFT JOIN AbsenceType ON Records.AbsenceType_Id = AbsenceType.Id
    LEFT JOIN WorkType ON Records.Work_Id = WorkType.Id
    LEFT JOIN [dbo].[User] ON Records.User_Id = [dbo].[User].Id
	LEFT JOIN [User] InvoiceUser ON Records.InvoiceSetBy = InvoiceUser.Id
	LEFT JOIN [User] CreatedByUser ON Records.CreatedBy = CreatedByUser.Id
	LEFT JOIN [User] UpdatedByUser On Records.Updated_By = UpdatedByUser.Id
    WHERE
        
    TypeFilter = @type
    AND StateFilter = @state
    AND (EmployeeFilter IN (SELECT * FROM [dbo].SplitString(@employees, ','))) 
	AND (OrderFilter IN (SELECT * FROM [dbo].SplitString(@orders, ','))) 
	AND (CustomerFilter IN (SELECT * FROM [dbo].SplitString(@customers, ','))) 
	Order by Records.Start_Date
END

GO
ALTER PROCEDURE [dbo].[P_GetHoursWithFiltersInDetails_Report]  
    -- Add the parameters for the stored procedure here  
    @type varchar(15),  
    @state varchar(20),  
    @fromdate varchar(50),  
    @tilldate varchar(50),  
    @orders varchar(MAX),  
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
        (Hour.Amount- IIF(Hour.Break_Hr is null, 0, Hour.Break_Hr)) as Amount,   
        Hour.Break_Hr,  
        Hour.Created_At,  
        Hour.Updated_At,  
        Hour.Not_Approved_Comment,  
        Hour.Parent_Id,  
        Hour.ExternalSystem_Id,  
        Hour.AbsenceType_Id,  
  Hour.Invoice_Id,  
  Hour.To_Invoice,  
  Hour.InvoiceSetAt,  
  Hour.InvoiceSetBy,  
  Hour.Updated_By,  
  Hour.CreatedBy,  
  Hour.Approved_By,  
  Hour.Approved_At,  
  Hour.Salary_Hours_State,
        IIF(@type = '', @type, Hour.Type) AS TypeFilter,  
        IIF(@state = '', @state, Hour.State) AS StateFilter,  
        IIF(@orders = '', 0, Hour.Order_Id) AS OrderFilter,  
        IIF(@employees = '', 0, Hour.User_Id) AS EmployeeFilter  
        FROM Hour  
        WHERE  
        (Hour.Start_Date >= CONVERT(DATETIME, @fromdate, 102)  
        AND Hour.End_Date <= CONVERT(DATETIME, @tilldate, 102))  
    )  
  
    SELECT   
    Records.Id,  
    Records.Type,  
    User_Id,  
 Work_Id,  
    State,  
    Comments,  
    Records.Start_Date,  
    Records.End_Date,  
    Amount,  
    Break_Hr,  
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
 ApprovedByUser.[Name] as ApprovedByName,  
    CASE   
        WHEN State = 'not_delivered' THEN 'Ikke levert'  
        WHEN State = 'delivered' THEN 'levert'  
        WHEN State = 'not_approved' THEN 'Ikke godkjent'  
        WHEN State = 'approved' THEN 'Godkjent'  
    END AS State_Name  
    From  
    Records  
    LEFT JOIN [Order] ON Records.Order_Id = [Order].Id  
 LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId  
    LEFT JOIN AbsenceType ON Records.AbsenceType_Id = AbsenceType.Id  
    LEFT JOIN WorkType ON Records.Work_Id = WorkType.Id  
    LEFT JOIN [dbo].[User] ON Records.User_Id = [dbo].[User].Id  
 LEFT JOIN [User] InvoiceUser ON Records.InvoiceSetBy = InvoiceUser.Id  
 LEFT JOIN [User] CreatedByUser ON Records.CreatedBy = CreatedByUser.Id  
 LEFT JOIN [User] UpdatedByUser On Records.Updated_By = UpdatedByUser.Id  
 LEFT JOIN [User] ApprovedByUser On Records.Approved_By = ApprovedByUser.Id  
  LEFT JOIN [UserRole] UserRole On UserRole.Id = [dbo].[User].Role_Id   
    WHERE  
    TypeFilter = @type  
    AND StateFilter = @state  
    AND (EmployeeFilter IN (SELECT * FROM [dbo].SplitString(@employees, ',')))   
 AND (OrderFilter IN (SELECT * FROM [dbo].SplitString(@orders, ',')))  
 Order by Records.Start_Date  
END