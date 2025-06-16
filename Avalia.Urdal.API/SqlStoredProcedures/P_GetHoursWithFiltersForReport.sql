CREATE OR ALTER  PROCEDURE [dbo].[P_GetHoursWithFiltersForReport]
    -- Add the parameters for the stored procedure here
    @type varchar(15),
    @state varchar(MAX),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @orders varchar(MAX),
	@customers varchar(MAX),
	@workTypes varchar(MAX),
    @absenceTypes varchar(MAX),
    @employees varchar(MAX),
	@departmentIds varchar(MAX),
	@employeeDepartmentIds varchar(MAX) = ''
AS
BEGIN
    SET NOCOUNT ON;
 
	DECLARE @fromdateDT DATETIME = CONVERT(DATETIME, @fromdate, 102);
    DECLARE @tilldateDT DATETIME = CONVERT(DATETIME, @tilldate, 102);
 
    WITH Records AS
    (
        SELECT 
        Hour.Id,
        Hour.Type,
        Hour.User_Id,
        Hour.Work_Id,
        Hour.State,
        Hour.Comments,
        -- Adjust Start_Date and End_Date based on @fromdateDT and @tilldateDT
            CASE 
                WHEN Hour.Type = 'working' THEN Hour.Start_Date
                WHEN Hour.Type = 'non_working' AND Hour.Start_Date < @fromdateDT THEN @fromdateDT
                ELSE Hour.Start_Date 
            END AS Start_Date,
 
            CASE 
                WHEN Hour.Type = 'working' THEN Hour.End_Date
                WHEN Hour.Type = 'non_working' AND Hour.End_Date > @tilldateDT THEN @tilldateDT
                ELSE Hour.End_Date
            END AS End_Date,
	   -- Total Working Days between original Start_Date and End_Date from DB (excluding weekends)
            (SELECT COUNT(*)
                FROM (
                    SELECT DATEADD(DAY, n.number, Hour.Start_Date) AS Date
                    FROM master.dbo.spt_values n
                    WHERE n.type = 'P' 
                      AND DATEADD(DAY, n.number, Hour.Start_Date) <= Hour.End_Date
                      AND DATENAME(WEEKDAY, DATEADD(DAY, n.number, Hour.Start_Date)) NOT IN ('Saturday', 'Sunday')
                ) AS OriginalWorkingDays
            ) AS Total_Working_Days,
 
            -- Filtered Working Days between Adjusted Start_Date and End_Date (excluding weekends)
            (SELECT COUNT(*)
                FROM (
                    SELECT DATEADD(DAY, n.number, 
                        CASE WHEN Hour.Start_Date < @fromdateDT THEN @fromdateDT ELSE Hour.Start_Date END
                    ) AS Date
                    FROM master.dbo.spt_values n
                    WHERE n.type = 'P' 
                      AND DATEADD(DAY, n.number, 
                        CASE WHEN Hour.Start_Date < @fromdateDT THEN @fromdateDT ELSE Hour.Start_Date END
                      ) <= CASE WHEN Hour.End_Date > @tilldateDT THEN @tilldateDT ELSE Hour.End_Date END
                      AND DATENAME(WEEKDAY, DATEADD(DAY, n.number, 
                        CASE WHEN Hour.Start_Date < @fromdateDT THEN @fromdateDT ELSE Hour.Start_Date END
                      )) NOT IN ('Saturday', 'Sunday')
                ) AS FilteredWorkingDays
            ) AS Filtered_Working_Days,
 
            Hour.Amount,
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
		Hour.HourAdditions,
		Hour.FieldOfExpertiseId,
		[Order].Id AS Order_Id,
		[Order].Number AS OrderNumber,
		[Order].Name AS OrderName,
		[Order].Description AS OrderDescription,
		[Order].SharePoint_Id as SharePoint_Id,
		[Order].Responsible_Id,
		[Order].Participant, 
		[Order].ProjectLead_Id,
		[Order].Status,
		[Order].Type_Id AS OrderTypeId,
		[Order].OrderDate,
		Customer.Name AS CustomerName,
		Customer.Id AS CustomerId,
		DATEPART(WK, Hour.Start_Date) AS StartDateWeekNr,
		Hour.Updated_By,
		Hour.CreatedBy
        FROM Hour
		LEFT JOIN [Order] ON Hour.Order_Id = [Order].Id
		LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
        LEFT JOIN [User] ON [User].Id = Hour.User_Id
        WHERE
		(@type = '' OR @type = Hour.Type) 
		AND (@state = '' OR (Hour.State IN (SELECT value FROM OPENJSON(@state))))
		
        
        AND ((@workTypes = '' AND @absenceTypes ='') 
				OR (@workTypes = '' AND @absenceTypes != '' AND ISJSON(@absenceTypes) = 1 AND [Hour].AbsenceType_Id IN (SELECT value FROM OPENJSON(@absenceTypes)))
				OR (@workTypes != '' AND @absenceTypes = '' AND ISJSON(@workTypes) = 1 AND [Hour].Work_Id IN (SELECT value FROM OPENJSON(@workTypes)))
				OR ((ISJSON(@absenceTypes) = 1 AND [Hour].AbsenceType_Id IN (SELECT value FROM OPENJSON(@absenceTypes))) OR (ISJSON(@workTypes) = 1 AND [Hour].Work_Id IN (SELECT value FROM OPENJSON(@workTypes))))
				)
        
        
        AND (@orders = '' OR (Hour.Order_Id IN (SELECT value FROM OPENJSON(@orders))))
		AND (@employees = '' OR (Hour.User_Id IN (SELECT value FROM OPENJSON(@employees))))
		AND (@customers = '' OR ([Order].CustomerId IN (SELECT value FROM OPENJSON(@customers))))
		AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds))))
		AND (@employeeDepartmentIds = '' OR ([User].Employee_DepartmentId IN (SELECT value FROM OPENJSON(@employeeDepartmentIds))))
        AND (
                (Hour.Type = 'working' AND Hour.Start_Date >= @fromdateDT AND Hour.End_Date <= @tilldateDT)
                OR
                (Hour.Type != 'working' AND (
                    (Hour.Start_Date <= @tilldateDT AND Hour.End_Date >= @fromdateDT)
                ))
            )
    )
 
    SELECT 
    Records.Id,
    Records.Type,
    User_Id,
	Work_Id,
    Records.State,
    Comments,
	Records.StartDateWeekNr,
    Records.Start_Date,
    Records.End_Date,
    -- Calculate the prorated Amount correctly
        CASE 
            WHEN Records.Type = 'working' THEN (Records.Amount - ISNULL(Records.Break_Hr, 0))
            ELSE 
                -- Prorate the amount based on the filtered and total working days
                (Records.Amount - ISNULL(Records.Break_Hr, 0)) 
                * (CAST(Records.Filtered_Working_Days AS FLOAT) / NULLIF(CAST(Records.Total_Working_Days AS FLOAT), 0))
        END AS Amount,
    Break_Hr,
	HourAdditions,
	Records.FieldOfExpertiseId,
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
	Records.OrderTypeId,
	Records.OrderDate,
	Records.SharePoint_Id as SharePoint_Id,
	Records.Responsible_Id,
	Records.Participant, 
	Records.ProjectLead_Id,
	Records.Status,
	Records.CustomerName,
	Records.CustomerId,
	Records.InvoiceSetAt,
	Records.InvoiceSetBy,
	Records.CreatedBy,
	Records.Updated_By,
    [Project].Number AS ProjectNumber,
    [Project].Id AS ProjectId,
    WorkType.Name AS WorkTypeName,
	WorkType.Number as WorkTypeNumber,
	WorkType.Ext_Salary_Code as WorkType_Ext_Salary_Code,
	WorkType.IsOvertime,
	WorkType.ExcludeFromTimeBank AS WorkTypeExcludeFromTimeBank,
    AbsenceType.Name AS AbsenceTypeName,
	AbsenceType.Ext_Salary_Code AS AbsenceType_Ext_Salary_Code,
    [User].Name AS EmployeeName,
    [User].Employee_Number AS Employee_Number,
	Department.Id AS Employee_DepartmentId,
	Department.Name as Employee_Department_Name,
	Department.Number as Employee_Department_Number,
	FieldOfExpertise.Name as Employee_FieldOfExpertise_Name,
	InvoiceUser.Name as InvoiceSetByName,
	InvoiceUser.Initial AS InvoiceSetByInitial,
	CreatedByUser.Initial AS CreatedByInitial,
	UpdatedByUser.Initial AS UpdatedByInitial,
	OrderDepartment.Name as Order_Department_Name,
	OrderDepartment.Number as Order_Department_Number,
    CASE 
        WHEN Records.State = 'not_delivered' THEN 'Ikke levert'
        WHEN Records.State = 'delivered' THEN 'levert'
        WHEN Records.State = 'not_approved' THEN 'Ikke godkjent'
        WHEN Records.State = 'approved' THEN 'Godkjent'
    END AS State_Name
    From
    Records
    LEFT JOIN [Order] ON Records.Order_Id = [Order].Id
    LEFT JOIN [Project] ON [Order].Project_Id = [Project].Id
	LEFT JOIN Department OrderDepartment ON OrderDepartment.Id = [Order].DepartmentId
	LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
    LEFT JOIN AbsenceType ON Records.AbsenceType_Id = AbsenceType.Id
    LEFT JOIN WorkType ON Records.Work_Id = WorkType.Id
    LEFT JOIN [dbo].[User] ON Records.User_Id = [dbo].[User].Id
	LEFT JOIN Department On Department.Id = [User].Employee_DepartmentId
	LEFT JOIN FieldOfExpertise On FieldOfExpertise.Id = Records.FieldOfExpertiseId
	LEFT JOIN [User] InvoiceUser ON Records.InvoiceSetBy = InvoiceUser.Id
	LEFT JOIN [User] CreatedByUser ON Records.CreatedBy = CreatedByUser.Id
	LEFT JOIN [User] UpdatedByUser On Records.Updated_By = UpdatedByUser.Id
	Order by Records.Start_Date
 
EXEC sp_recompile P_GetHoursWithFiltersForReport
 
END