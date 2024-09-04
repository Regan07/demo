CREATE OR ALTER PROCEDURE [dbo].[P_PaginateNotes]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),
	@order int,
	@leadIds NVARCHAR(max),
	@customerIds NVARCHAR(max),
	@orderIds NVARCHAR(max),
	@employeeIds NVARCHAR(max),
	@appointmentIds NVARCHAR(max),
	@equipmentIds NVARCHAR(max),
	@createdByIds NVARCHAR(max),
	@taskIds NVARCHAR(max),
	-- created date
	@created_from datetime,
	@created_till datetime

AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        Note.*,
		cst.Name as CustomerName,
		led.Name as LeadName,
		cb.Name as CreatedByName,
		ub.Name as UpdatedByName,
		ord.name as OrderName,
		employee.name as EmployeeName,
		Appointment.name as AppointmentName,
		AppointmentCustomer.Name as AppointmentCustomerName,
		AppointmentCustomer.Id as AppointmentCustomerId,
		AppointmentOrder.Name as AppointmentOrderName,
		AppointmentOrder.Id as AppointmentOrderId,
		AppointmentLead.Name as AppointmentLeadName,
		AppointmentLead.Id as AppointmentLeadId,
		AppointmentEmployee.Name as AppointmentEmployeeName,
		AppointmentEmployee.Id as AppointmentEmployeeId,
		Equipment.Number as EquipmentNumber,
		Equipment.Machine as EquipmentName,
		Todo.Title as TaskName,
		count(Note.Id) over() as Total
        FROM [Note]
		LEFT JOIN [User] AS cb On cb.Id = Note.CreatedBy
		LEFT JOIN [Customer] AS cst On cst.Id = Note.CustomerId
		LEFT JOIN [Lead] AS led On led.Id = Note.LeadId
		LEFT JOIN [Order] AS ord On ord.Id = Note.OrderId
		LEFT JOIN [User] AS ub On ub.Id = Note.UpdatedBy
		LEFT JOIN [User] AS employee On employee.Id = Note.EmployeeId
		LEFT JOIN [Appointment] AS Appointment On appointment.Id = Note.AppointmentId
		LEFT JOIN [Customer] AS AppointmentCustomer On Appointment.CustomerId = AppointmentCustomer.Id
		LEFT JOIN [Order] AS AppointmentOrder On Appointment.OrderId = AppointmentOrder.Id
		LEFT JOIN [Lead] AS AppointmentLead On Appointment.LeadId = AppointmentLead.Id
		LEFT JOIN [User] AS AppointmentEmployee On Appointment.AppointmentFor = AppointmentEmployee.Id
		LEFT JOIN [Equipment] AS Equipment On equipment.Id = Note.EquipmentId
		LEFT JOIN [Todo] AS Todo On Todo.Id = Note.TaskId
		WHERE 
		(@leadIds = '' 
			OR (Note.LeadId IN (SELECT value FROM OPENJSON(@leadIds)))
			OR (AppointmentLead.Id IN (SELECT value FROM OPENJSON(@leadIds)))
			)
		AND
		(@customerIds = ''  
			OR (Note.CustomerId IN (SELECT value FROM OPENJSON(@customerIds)))
			OR (AppointmentCustomer.Id IN (SELECT value FROM OPENJSON(@customerIds)))
			)
		AND 
		(@orderIds = '' 
			OR (Note.OrderId IN (SELECT value FROM OPENJSON(@orderIds)))
			OR (AppointmentOrder.Id IN (SELECT value FROM OPENJSON(@orderIds)))
			)
		AND 
		(@employeeIds = '' OR (Note.EmployeeId IN (SELECT value FROM OPENJSON(@employeeIds))))
		AND 
		(@equipmentIds = '' OR (Note.EquipmentId IN (SELECT value FROM OPENJSON(@equipmentIds))))
		AND 
		(@appointmentIds ='' OR (Note.AppointmentId IN (SELECT value FROM OPENJSON(@appointmentIds))))
		AND 
		(@taskIds = '' OR (Note.TaskId IN (SELECT value FROM OPENJSON(@taskIds))))
	)
	
	SELECT * From Records
	WHERE
		( 
			CustomerName LIKE '%'+@search+'%'
			OR LeadName LIKE '%'+@search+'%'
			OR EmployeeName LIKE '%'+@search+'%'
			OR AppointmentName LIKE '%'+@search+'%'
			OR OrderName LIKE '%'+@search+'%'
			OR CreatedByName LIKE '%'+@search+'%'
			OR OrderName LIKE '%'+@search+'%'
			OR Content LIKE '%'+@search+'%'
			OR EquipmentNumber LIKE '%'+@search+'%'
			OR TaskName LIKE '%'+@search+'%'
			OR COALESCE(FORMAT(Records.CreatedOn, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
			)
		AND (@createdByIds = '' OR (Records.CreatedBy IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
		AND ((@created_from = CAST('1753-01-01 00:00:00.000' AS DATETIME) AND @created_till = CAST('9999-12-31 23:59:59' AS DATETIME)) OR (Records.CreatedOn >= @created_from AND Records.CreatedOn <= @created_till))
	ORDER BY 
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
	CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC, 
	CASE WHEN @sortcolumn = 'leadname' AND @order = 0 THEN LeadName END ASC,  
	CASE WHEN @sortcolumn = 'leadname' AND @order = 1 THEN LeadName END DESC,
	CASE WHEN @sortcolumn = 'ordername' AND @order = 0 THEN OrderName END ASC,
	CASE WHEN @sortcolumn = 'ordername' AND @order = 1 THEN OrderName END DESC,
	CASE WHEN @sortcolumn = 'employeename' AND @order = 0 THEN OrderName END ASC,
	CASE WHEN @sortcolumn = 'employeename' AND @order = 1 THEN OrderName END DESC,
	CASE WHEN @sortcolumn = 'appointmentname' AND @order = 0 THEN OrderName END ASC,
	CASE WHEN @sortcolumn = 'appointmentname' AND @order = 1 THEN OrderName END DESC,
	CASE WHEN @sortcolumn = 'createdon' AND @order = 0 THEN CreatedOn END ASC,  
	CASE WHEN @sortcolumn = 'createdon' AND @order = 1 THEN CreatedOn END DESC,
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 0 THEN CreatedByName END ASC,  
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 1 THEN CreatedByName END DESC,
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 0 THEN UpdatedOn END ASC,  
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 1 THEN UpdatedOn END DESC,
	CASE WHEN @sortcolumn = 'content' AND @order = 0 THEN Content END ASC,  
	CASE WHEN @sortcolumn = 'content' AND @order = 1 THEN Content END DESC,
	CASE WHEN @sortcolumn = 'equipmentnumber' AND @order = 0 THEN equipmentnumber END ASC,  
	CASE WHEN @sortcolumn = 'equipmentnumber' AND @order = 1 THEN equipmentnumber END DESC,
	CASE WHEN @sortcolumn = 'taskname' AND @order = 0 THEN TaskName END ASC,  
	CASE WHEN @sortcolumn = 'taskname' AND @order = 1 THEN TaskName END DESC
	offset @offset rows  
	FETCH NEXT @limit rows only
	EXEC sp_recompile P_PaginateNotes
END
