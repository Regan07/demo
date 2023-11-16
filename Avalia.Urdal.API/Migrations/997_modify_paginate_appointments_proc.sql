ALTER   PROCEDURE [dbo].[P_PaginateAppointments]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255), 
    @SortColumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
	@user_id int,
	@leadIds varchar(max),
	@customerIds varchar(max),
	@orderIds varchar(max),
	@typeIds varchar(max),
	@statusIds varchar(MAX),
	@appointmentForIds varchar(max),
	@dateFrom datetime,
	@dateTill datetime,
	@myAppointmentOnly int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	DECLARE @SqlQuery NVARCHAR(MAX)

	
	SET @SqlQuery = '
	WITH Records AS
    (SELECT  
        Appointment.*,
		IIF([Order].Id is not null, OrderCustomer.Name, [Customer].Name) AS Customer_Name,
		IIF([Order].Id is not null, OrderCustomer.Id, Appointment.CustomerId) AS Customer_Id,
		[Order].Name AS Order_Name,
		[Order].Number AS Order_Number,
		[Lead].Name AS Lead_Name,
		ct.Name as TypeName,
		ct.ShortName as TypeShortName,
		cs.Name as StatusName,
		cs.ShortName as StatusShortName,
		AppointmentFor.Name As AppointmentForName
        FROM Appointment
		LEFT JOIN [Order] On [Order].Id = Appointment.OrderId
		LEFT JOIN [Customer] On Customer.Id = Appointment.CustomerId
		LEFT JOIN [Customer] as OrderCustomer On OrderCustomer.Id = [Order].CustomerId
		LEFT JOIN [Lead] On [Lead].Id = Appointment.LeadId
		LEFT JOIN [Customer] AS apcu On apcu.Id = Appointment.CustomerId
		LEFT JOIN CalendarMeetingType AS ct On ct.Id = Appointment.[Type]
		LEFT JOIN CalendarMeetingState AS cs On cs.Id = Appointment.[Status]
		LEFT JOIN [User] AS AppointmentFor On AppointmentFor.Id = Appointment.AppointmentFor
		WHERE 
		(@statusIds = '''' OR (ISJSON(@statusIds) = 1 AND (Appointment.Status IN (SELECT value FROM OPENJSON(@statusIds))))) -- status filter
		AND (@typeIds = '''' OR (ISJSON(@typeIds) = 1 AND (Appointment.Type IN (SELECT value FROM OPENJSON(@typeIds))))) -- type filter
		AND (@leadIds = '''' OR (ISJSON(@leadIds) = 1 AND (Appointment.LeadId IN (SELECT value FROM OPENJSON(@leadIds))))) -- lead filter
		AND (@customerIds = '''' OR (ISJSON(@customerIds) = 1 AND (Appointment.CustomerId IN (SELECT value FROM OPENJSON(@customerIds))))) -- customer filter
		AND (@orderIds = '''' OR (ISJSON(@orderIds) = 1 AND (Appointment.OrderId IN (SELECT value FROM OPENJSON(@orderIds))))) -- order filter
		AND (@appointmentForIds = '''' OR (ISJSON(@appointmentForIds) = 1 AND (Appointment.AppointmentFor IN (SELECT value FROM OPENJSON(@appointmentForIds))))) -- appointmentFor filter
		AND (@dateFrom IS NULL OR Appointment.StartDate >= @dateFrom)
		AND (@dateTill IS NULL OR Appointment.StartDate <= @dateTill)
		AND (@myAppointmentOnly = 0 OR 
							((@user_id = Appointment.AppointmentFor) 
								OR (Appointment.Responsible is not null and Appointment.Responsible != '''' and ISJSON(Appointment.Responsible) = 1 and @user_id IN (SELECT value FROM OPENJSON(Appointment.Responsible)))
								))
	)
	
	SELECT *, 
		count(*) over() as Total 
		From Records 
		WHERE
		( 
			Name LIKE ''%''+@search+''%''
			OR CONVERT(VARCHAR(25), StartDate, 126) LIKE ''%''+@search+''%''  
			OR Email LIKE ''%''+@search+''%''
			OR Customer_Name LIKE ''%''+@search+''%''
			OR Order_Name LIKE ''%''+@search+''%''
			OR Order_Number LIKE ''%''+@search+''%''
			OR Lead_Name LIKE ''%''+@search+''%''
			OR TypeShortName LIKE ''%''+@search+''%''
			OR TypeName LIKE ''%''+@search+''%''
			OR StatusName LIKE ''%''+@search+''%''
			OR StatusShortName LIKE ''%''+@search+''%''
			OR AppointmentForName LIKE ''%''+@search+''%''
			OR COALESCE(FORMAT(StartDate, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
		)
		ORDER BY '+ QUOTENAME(@SortColumn) + N' ' + @sortOrder + N', StartAt ' + @sortOrder + N'
		offset @offset rows  
		FETCH NEXT @limit rows only'

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @user_id int, @leadIds varchar(max), @customerIds varchar(max), @orderIds varchar(max), @typeIds varchar(max), @statusIds varchar(MAX), @appointmentForIds varchar(max), @dateFrom datetime, @dateTill datetime, @myAppointmentOnly int',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @user_id, @leadIds, @customerIds, @orderIds, @typeIds, @statusIds, @appointmentForIds, @dateFrom, @dateTill, @myAppointmentOnly

	EXEC sp_recompile P_PaginateAppointments
END
Go