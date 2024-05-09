ALTER     PROCEDURE [dbo].[P_GetCustomerPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),  
    @contacttype int,  
    @status int,
    @customerpriority int,
	@responsibleIds varchar(MAX),
	@nextVisitFrom datetime,
	@nextVisitTill datetime
AS
BEGIN



	IF OBJECT_ID('tempdb..#TopRankedAppointments') IS NOT NULL
		DROP TABLE #TopRankedAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #TopRankedAppointments (CustomerId INT, NextAppointmentDate DATE, NextAppointmentStatus INT);
	INSERT INTO #TopRankedAppointments (CustomerId, NextAppointmentDate, NextAppointmentStatus)
		SELECT
			Customer.Id,
			MIN(Appointment.StartDate) AS NextAppointmentDate,
			AppointmentStatus.Id AS NextAppointmentStatus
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
			Customer.Id,
			AppointmentStatus.Id;

	
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
	SELECT count(*) FROM (
							SELECT  Customer.*,
							U.Name as ResponsibleName,
							DATEADD(MONTH, Customer.IntervalVisit, IIF(lad.NextAppointmentDate is null, NULL, lad.NextAppointmentDate)) as NextVisitDate
							FROM [dbo].[Customer] AS Customer
							LEFT JOIN #TopRankedAppointments as lad ON lad.CustomerId = Customer.Id
							LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
							WHERE 
									
									((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
								AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
								AND (@responsibleIds = '' OR (Customer.ResponsibleId IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- responsible filter
								AND ((@customerpriority = 0) OR (@customerpriority = Customer.Priority))
								AND (Customer.Name LIKE '%' + @search + '%'
							   OR Customer.Email LIKE '%' + @search + '%'
							   OR Customer.Custom_Number LIKE '%' + @search + '%'
							   OR Customer.Phone LIKE '%' + @search + '%'
							   OR Customer.Website LIKE '%' + @search + '%'
							   OR Customer.OrganizationNumber LIKE '%' + @search + '%'
							   OR Customer.Industry LIKE '%' + @search + '%'
							   OR U.Name LIKE '%' + @search + '%')
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
	WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
		
	EXEC sp_recompile P_GetCustomerPaginationTotalCount

END

GO

ALTER  PROCEDURE [dbo].[P_PaginateCustomers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),  
    @contacttype int,  
    @status int,
    @customerpriority int,
	@responsibleIds varchar(MAX),
	@nextVisitFrom datetime,
	@nextVisitTill datetime
AS  
BEGIN  

	IF OBJECT_ID('tempdb..#TopRankedAppointments') IS NOT NULL
		DROP TABLE #TopRankedAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #TopRankedAppointments (CustomerId INT, NextAppointmentDate DATE, NextAppointmentStatus INT);
	INSERT INTO #TopRankedAppointments (CustomerId, NextAppointmentDate, NextAppointmentStatus)
		SELECT
			Customer.Id,
			MIN(Appointment.StartDate) AS NextAppointmentDate,
			AppointmentStatus.Id AS NextAppointmentStatus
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
			Customer.Id,
			AppointmentStatus.Id;

	IF OBJECT_ID('tempdb..#UpcomingAppointments') IS NOT NULL
		DROP TABLE #UpcomingAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #UpcomingAppointments (CustomerId INT, [Date] DATE, Id INT, StartAt varchar(100), EndAt varchar(100), NextAppointmentName varchar(255));
	INSERT INTO #UpcomingAppointments (CustomerId, [Date], Id, StartAt, EndAt, NextAppointmentName)
		SELECT
			Customer.Id,
			MIN(Appointment.StartDate) AS [Date],
			Appointment.Id AS Id,
			Appointment.StartAt AS StartAt,
			Appointment.EndAt AS EndAt,
			Appointment.Name AS NextAppointmentName
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND (AppointmentStatus.IsClosed is null Or AppointmentStatus.IsClosed != 1)
		GROUP BY
			Customer.Id,
			Appointment.StartAt,
			Appointment.EndAt,
			Appointment.Id,
			Appointment.Name;


    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CountQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX)
	DECLARE @NextVisitFilterQuery NVARCHAR(MAX)

    -- COMMON SEARCH QUERY
    SET @CommonSearchQuery = '
    WHERE ((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
            AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
			AND (@responsibleIds = '''' OR (Customer.ResponsibleId IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- responsible filter
            AND ((@customerpriority = 0) OR (@customerpriority = Customer.Priority))
            AND (Customer.Name LIKE ''%'' + @search + ''%''
           OR Customer.Email LIKE ''%'' + @search + ''%''
           OR Customer.Custom_Number LIKE ''%'' + @search + ''%''
           OR Customer.Phone LIKE ''%'' + @search + ''%''
           OR Customer.Website LIKE ''%'' + @search + ''%''
           OR Customer.OrganizationNumber LIKE ''%'' + @search + ''%''
           OR Customer.Industry LIKE ''%'' + @search + ''%''
           OR U.Name LIKE ''%'' + @search + ''%'')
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
		                    AND YEAR([Invoice].CreatedOn) = (Year(GETDATE()) - 1)) As TotalSaleLastYear,
		UpcomingAppointment.Id as NextAppointmentId,
		UpcomingAppointment.NextAppointmentName as NextAppointmentName,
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
        FROM  (SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
        SELECT  Customer.*,
        U.Name as ResponsibleName,
		DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.NextAppointmentDate is null, NULL, lad.NextAppointmentDate)) as NextVisitDate
        FROM [dbo].[Customer] AS Customer
		LEFT JOIN #TopRankedAppointments as lad ON lad.CustomerId = Customer.Id
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
        ' + @CommonSearchQuery + '
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
	'+ @NextVisitFilterQuery +') AS CustomersWithRowNumbers_2
	LEFT JOIN #UpcomingAppointments as UpcomingAppointment ON UpcomingAppointment.CustomerId = CustomersWithRowNumbers_2.Id
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    '

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @contactType INT, @status INT, @responsibleIds varchar(MAX), @customerpriority INT, @nextVisitFrom datetime, @nextVisitTill datetime',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @contacttype, @status, @responsibleIds, @customerpriority, @nextVisitFrom, @nextVisitTill


    EXEC sp_recompile P_PaginateCustomers
END

GO