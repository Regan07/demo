ALTER PROCEDURE [dbo].[P_PaginateNotes]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadId int,
	@customerId int,
	@orderId int,
	@employeeId int,
	@appointmentId int,
	@createdByIds NVARCHAR(max),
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
		count(Note.Id) over() as Total
        FROM [Note]
		LEFT JOIN [User] AS cb On cb.Id = Note.CreatedBy
		LEFT JOIN [Customer] AS cst On cst.Id = Note.CustomerId
		LEFT JOIN [Lead] AS led On led.Id = Note.LeadId
		LEFT JOIN [Order] AS ord On ord.Id = Note.OrderId
		LEFT JOIN [User] AS ub On ub.Id = Note.UpdatedBy
		LEFT JOIN [User] AS employee On employee.Id = Note.EmployeeId
		WHERE 
		(@leadId = 0 OR @leadId = Note.LeadId)
		AND 
		(@customerId = 0 OR @customerId = Note.CustomerId)
		AND 
		(@orderId = 0 OR @orderId = Note.OrderId)
		AND 
		(@employeeId = 0 OR @employeeId = Note.EmployeeId)
		AND 
		(@appointmentId = 0 OR @appointmentId = Note.AppointmentId)
	)
	
	SELECT * From Records
	WHERE
		( 
			CustomerName LIKE '%'+@search+'%'
			OR LeadName LIKE '%'+@search+'%'
			OR CreatedByName LIKE '%'+@search+'%'
			OR OrderName LIKE '%'+@search+'%'
			OR Content LIKE '%'+@search+'%'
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
	CASE WHEN @sortcolumn = 'createdon' AND @order = 0 THEN CreatedOn END ASC,  
	CASE WHEN @sortcolumn = 'createdon' AND @order = 1 THEN CreatedOn END DESC,
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 0 THEN CreatedByName END ASC,  
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 1 THEN CreatedByName END DESC,
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 0 THEN UpdatedOn END ASC,  
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 1 THEN UpdatedOn END DESC,
	CASE WHEN @sortcolumn = 'content' AND @order = 0 THEN Content END ASC,  
	CASE WHEN @sortcolumn = 'content' AND @order = 1 THEN Content END DESC
	offset @offset rows  
	FETCH NEXT @limit rows only
	EXEC sp_recompile P_PaginateNotes
END
Go