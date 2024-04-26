-- Total procedure
ALTER     PROCEDURE [dbo].[P_GetCustomerPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),  
	@customerTypes NVARCHAR(MAX),
    @status int,
    @customerpriority int,
	@responsibleIds varchar(MAX),
	@secondaryResponsibleIds varchar(MAX),
	@nextVisitFrom datetime,
	@nextVisitTill datetime,
	@meetingstatusid int,
	@meetingtypeid int,
	@havingWithPastIncompleteAppointment int,
	@showRecordsByResponsibleFor int, -- 1-Primary or Secondary; 2-Primary; 3-Secondary
	@showAvailable bit, -- Show available - consider primary responsible alone
	@userId int,
	@showOnlyAvailable bit,
	@customerClub int
AS
BEGIN



	IF OBJECT_ID('tempdb..#NextAppointments') IS NOT NULL
		DROP TABLE #NextAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #NextAppointments (CustomerId INT, [Date] DATE);
	INSERT INTO #NextAppointments (CustomerId, [Date])
		SELECT
			Customer.Id,
			MIN(Appointment.StartDate) AS [Date]
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate >= CAST(GETDATE() AS Date)
			AND AppointmentStatus.WillCalculateNextVisit = 1
		GROUP BY
			Customer.Id;

	IF OBJECT_ID('tempdb..#UpcomingAppointments') IS NOT NULL
		DROP TABLE #UpcomingAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #UpcomingAppointments (CustomerId INT, [Date] DATE, Id INT, [Status] int, [Type] int, StartAt varchar(100), EndAt varchar(100), [Name] varchar(255));
	INSERT INTO #UpcomingAppointments (CustomerId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name])
	Select CustomerId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name] from (SELECT
			Customer.Id AS CustomerId,
			Appointment.Id AS Id,
			Appointment.Status AS [Status],
			Appointment.Type AS [Type],
			Appointment.StartAt AS StartAt,
			Appointment.EndAt AS EndAt,
			Appointment.StartDate AS [Date],
			Appointment.Name AS [Name],
			ROW_NUMBER() OVER (PARTITION BY Customer.Id ORDER BY Appointment.StartDate ASC) AS rn
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND (AppointmentStatus.IsClosed IS NULL OR AppointmentStatus.IsClosed != 1)) as results WHERE results.rn = 1;

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
	SELECT count(*) FROM (
							SELECT  Customer.*,
							U.Name as ResponsibleName,
							IIF(((DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] IS NULL, NULL, lad.[Date]))) >  CAST(GETDATE() AS Date)),
								 (DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] IS NULL, NULL, lad.[Date]))),
								NULL) as NextVisitDate
							-- DATEADD(MONTH, Customer.IntervalVisit, IIF(lad.[Date] is null, NULL, lad.[Date])) as NextVisitDate
							FROM [dbo].[Customer] AS Customer
							LEFT JOIN #NextAppointments as lad ON lad.CustomerId = Customer.Id
							LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
							LEFT JOIN [dbo].[User] AS secondaryResponsible ON Customer.SecondaryResponsibleId = secondaryResponsible.Id
							LEFT JOIN #UpcomingAppointments as UpcomingAppointment ON UpcomingAppointment.CustomerId = Customer.Id
							LEFT JOIN (SELECT Note.CustomerId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.CustomerId) AS CustomerLastNote ON Customer.Id = CustomerLastNote.CustomerId
							WHERE 
									
							(
								@customerTypes = ''
								OR (
									(3 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsCustomer = 1)
									OR (2 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsSupplier = 1)
									OR (1 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsPrivateCustomer = 1)
								)
							)
							AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
							AND (@customerClub = -1 OR (@customerClub = 1 AND Customer.CustomerClub = 1) OR (@customerClub = 0 AND (Customer.CustomerClub = 0 OR Customer.CustomerClub IS NULL) ))
							AND 
							(
								(@showOnlyAvailable = 1 AND (Customer.ResponsibleId IS NULL OR Customer.ResponsibleId = 0))
								OR
								(@showOnlyAvailable = 0 AND
									(
										(
											@showRecordsByResponsibleFor = 0
											OR
											(@showRecordsByResponsibleFor = 1 AND (Customer.ResponsibleId = @userId OR Customer.SecondaryResponsibleId = @userId))
											OR
											(@showRecordsByResponsibleFor = 2 AND Customer.ResponsibleId = @userId)
											OR
											(@showRecordsByResponsibleFor = 3 AND Customer.SecondaryResponsibleId = @userId)
										)
										OR 
										(@showAvailable = 1 AND (Customer.ResponsibleId IS NULL OR Customer.ResponsibleId = 0))
									)
								)
							)
							AND (@responsibleIds = '' OR (Customer.ResponsibleId IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- primary responsible filter
							AND (@secondaryResponsibleIds = '' OR (Customer.SecondaryResponsibleId IN (SELECT value FROM OPENJSON(@secondaryResponsibleIds)))) -- secondary responsible filter
							AND ((@customerpriority = 0) OR (@customerpriority = Customer.Priority))
							AND (@meetingstatusid = 0 OR (@meetingstatusid = UpcomingAppointment.[Status]))
							AND (@meetingtypeid = 0 OR (@meetingtypeid = UpcomingAppointment.Type))
							AND (@havingWithPastIncompleteAppointment = 0 OR (UpcomingAppointment.Id is not null AND UpcomingAppointment.Id > 0))
							AND (Customer.Name LIKE '%' + @search + '%'
							   OR Customer.Email LIKE '%' + @search + '%'
							   OR Customer.Custom_Number LIKE '%' + @search + '%'
							   OR Customer.Phone LIKE '%' + @search + '%'
							   OR Customer.Website LIKE '%' + @search + '%'
							   OR Customer.Address LIKE '%' + @search + '%'
							   OR Customer.PostCode LIKE '%' + @search + '%'
							   OR Customer.City LIKE '%' + @search + '%'
							   OR Customer.Country LIKE '%' + @search + '%'
							   OR Customer.OrganizationNumber LIKE '%' + @search + '%'
							   OR Customer.Industry LIKE '%' + @search + '%'
							   OR U.Name LIKE '%' + @search + '%'
							   OR secondaryResponsible.Name LIKE '%' + @search + '%'
							   OR COALESCE(FORMAT(CustomerLastNote.CreatedOn, 'dd.MM.yyyy HH:mm:ss'), null) LIKE '%' + @search + '%')
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
	WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
		
	EXEC sp_recompile P_GetCustomerPaginationTotalCount

END

Go


ALTER  PROCEDURE [dbo].[P_PaginateCustomers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @customerTypes NVARCHAR(MAX),
    @status int,
    @customerpriority int,
	@responsibleIds varchar(MAX),
	@secondaryResponsibleIds varchar(MAX),
	@nextVisitFrom datetime,
	@nextVisitTill datetime,
	@meetingstatusid int,
	@meetingtypeid int,
	@havingWithPastIncompleteAppointment int,
	@showRecordsByResponsibleFor int, -- 1-Primary or Secondary; 2-Primary; 3-Secondary
	@showAvailable bit, -- Show available - consider primary responsible alone
	@userId int,
	@showOnlyAvailable bit,
	@customerClub int
AS  
BEGIN  

	IF OBJECT_ID('tempdb..#NextAppointments') IS NOT NULL
		DROP TABLE #NextAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #NextAppointments (CustomerId INT, [Date] DATE);
	INSERT INTO #NextAppointments (CustomerId, [Date])
		SELECT
			Customer.Id as CustomerId,
		MAX(Appointment.StartDate) AS [Date]
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND AppointmentStatus.WillCalculateNextVisit = 1
			AND AppointmentStatus.IsClosed = 1
		GROUP BY
			Customer.Id;

	IF OBJECT_ID('tempdb..#UpcomingAppointments') IS NOT NULL
		DROP TABLE #UpcomingAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #UpcomingAppointments (CustomerId INT, [Date] DATE, Id INT, [Status] int, [Type] int, StartAt varchar(100), EndAt varchar(100), [Name] varchar(255));
	INSERT INTO #UpcomingAppointments (CustomerId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name])
	Select CustomerId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name] from (SELECT
			Customer.Id AS CustomerId,
			Appointment.Id AS Id,
			Appointment.Status AS [Status],
			Appointment.Type AS [Type],
			Appointment.StartAt AS StartAt,
			Appointment.EndAt AS EndAt,
			Appointment.StartDate AS [Date],
			Appointment.Name AS [Name],
			ROW_NUMBER() OVER (PARTITION BY Customer.Id ORDER BY Appointment.StartDate ASC) AS rn
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND (AppointmentStatus.IsClosed IS NULL OR AppointmentStatus.IsClosed != 1)) as results WHERE results.rn = 1;

    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX)
	DECLARE @NextVisitFilterQuery NVARCHAR(MAX)

    -- COMMON SEARCH QUERY
    SET @CommonSearchQuery = '
    WHERE 
		(
			@customerTypes = ''''
			OR (
				(3 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsCustomer = 1)
				OR (2 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsSupplier = 1)
				OR (1 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsPrivateCustomer = 1)
			)
		)
        AND (@status = -1 OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
		AND (@customerClub = -1 OR (@customerClub = 1 AND Customer.CustomerClub = 1) OR (@customerClub = 0 AND Customer.CustomerClub != 1))
		AND 
		(
			(@showOnlyAvailable = 1 AND (Customer.ResponsibleId IS NULL OR Customer.ResponsibleId = 0))
			OR
			(@showOnlyAvailable = 0 AND
				(
					(
						@showRecordsByResponsibleFor = 0
						OR
						(@showRecordsByResponsibleFor = 1 AND (Customer.ResponsibleId = @userId OR Customer.SecondaryResponsibleId = @userId))
						OR
						(@showRecordsByResponsibleFor = 2 AND Customer.ResponsibleId = @userId)
						OR
						(@showRecordsByResponsibleFor = 3 AND Customer.SecondaryResponsibleId = @userId)
					)
					OR 
					(@showAvailable = 1 AND (Customer.ResponsibleId IS NULL OR Customer.ResponsibleId = 0))
				)
			)
		)
		AND (@responsibleIds = '''' OR (Customer.ResponsibleId IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- primary responsible filter
		AND (@secondaryResponsibleIds = '''' OR (Customer.SecondaryResponsibleId IN (SELECT value FROM OPENJSON(@secondaryResponsibleIds)))) -- secondary responsible filter
        AND (@customerpriority = 0 OR (@customerpriority = Customer.Priority))
        AND (@meetingstatusid = 0 OR (@meetingstatusid = UpcomingAppointment.[Status]))
        AND (@meetingtypeid = 0 OR (@meetingtypeid = UpcomingAppointment.Type))
		AND (@havingWithPastIncompleteAppointment = 0 OR (UpcomingAppointment.Id is not null AND UpcomingAppointment.Id > 0))
        AND (Customer.Name LIKE ''%'' + @search + ''%''
           OR Customer.Email LIKE ''%'' + @search + ''%''
           OR Customer.Custom_Number LIKE ''%'' + @search + ''%''
           OR Customer.Phone LIKE ''%'' + @search + ''%''
           OR Customer.Website LIKE ''%'' + @search + ''%''
           OR Customer.PostCode LIKE ''%'' + @search + ''%''
           OR Customer.Address LIKE ''%'' + @search + ''%''
           OR Customer.City LIKE ''%'' + @search + ''%''
           OR Customer.Country LIKE ''%'' + @search + ''%''
           OR Customer.OrganizationNumber LIKE ''%'' + @search + ''%''
           OR Customer.Industry LIKE ''%'' + @search + ''%''
           OR U.Name LIKE ''%'' + @search + ''%''
		   OR secondaryResponsible.Name LIKE ''%'' + @search + ''%''
		   OR COALESCE(FORMAT(CustomerLastNote.CreatedOn, ''dd.MM.yyyy HH:mm:ss''), null) LIKE ''%'' + @search + ''%'')
    '
	-- NEXT VISIT FILTER

	
	 SET @NextVisitFilterQuery = IIF (@nextVisitFrom is not null or @nextVisitTill is not null, ' 
					   WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
							', '');
							

    -- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
    SELECT 
		CustomersWithRowNumbers_2.*,
		(SELECT ISNULL(SUM(Total_Sum), 0) FROM  [Invoice] 
                        WHERE 
							[Invoice].Customer_Id = CustomersWithRowNumbers_2.Id
		                    AND YEAR([Invoice].CreatedOn) = Year(GETDATE())) As TotalSaleThisYear,
		(SELECT ISNULL(SUM(Total_Sum), 0) FROM  [Invoice] 
                        WHERE 
							[Invoice].Customer_Id = CustomersWithRowNumbers_2.Id
		                    AND YEAR([Invoice].CreatedOn) = (Year(GETDATE()) - 1)) As TotalSaleLastYear
        FROM  (SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
        SELECT  Customer.*,
		CustomerLastNote.CreatedOn As LastNoteAddedAt,
        U.Name as ResponsibleName,
        secondaryResponsible.Name as SecondaryResponsibleName,
		IIF(((DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] is null, NULL, lad.[Date]))) >  CAST(GETDATE() AS Date)),
			 (DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] is null, NULL, lad.[Date]))),
			NULL) as NextVisitDate,

		-- DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] is null, NULL, lad.[Date])) as NextVisitDate,
		UpcomingAppointment.Id as NextAppointmentId,
		UpcomingAppointment.Name as NextAppointmentName,
		UpcomingAppointment.[Status] as NextAppointmentStatus,
		UpcomingAppointment.[Date] as NextAppointmentStartDate,
		CASE
		WHEN UpcomingAppointment.[Date] = CAST(GETDATE() AS Date) THEN 1
			ELSE 0
		END AS IsAppointmentToday,
		CASE
				WHEN UpcomingAppointment.[Date] = CAST(GETDATE() AS Date) THEN ''yellow''
				WHEN UpcomingAppointment.[Date] < CAST(GETDATE() AS Date) THEN ''red''
				ELSE ''''
				END AS AppointmentColor,
		UpcomingAppointment.StartAt as NextAppointmentStartAt,
		UpcomingAppointment.EndAt as NextAppointmentEndAt
        FROM [dbo].[Customer] AS Customer
		LEFT JOIN #NextAppointments as lad ON lad.CustomerId = Customer.Id
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
		LEFT JOIN [dbo].[User] AS secondaryResponsible ON Customer.SecondaryResponsibleId = secondaryResponsible.Id
		LEFT JOIN #UpcomingAppointments as UpcomingAppointment ON UpcomingAppointment.CustomerId = Customer.Id
		LEFT JOIN (SELECT Note.CustomerId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.CustomerId) AS CustomerLastNote ON Customer.Id = CustomerLastNote.CustomerId
		        ' + @CommonSearchQuery + '
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
	'+ @NextVisitFilterQuery +') AS CustomersWithRowNumbers_2
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    '

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerTypes NVARCHAR(MAX), @status INT, @responsibleIds varchar(MAX), 
									@customerpriority INT, @nextVisitFrom datetime, @nextVisitTill datetime, @meetingstatusid int, @meetingtypeid int, @havingWithPastIncompleteAppointment int, 
									@secondaryResponsibleIds varchar(MAX), @showRecordsByResponsibleFor int, @showAvailable bit, @userId int, @showOnlyAvailable bit, @customerClub int',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @customerTypes, @status, @responsibleIds,
									@customerpriority, @nextVisitFrom, @nextVisitTill, @meetingstatusid, @meetingtypeid, @havingWithPastIncompleteAppointment, 
									@secondaryResponsibleIds, @showRecordsByResponsibleFor, @showAvailable, @userId, @showOnlyAvailable, @customerClub


    EXEC sp_recompile P_PaginateCustomers
END