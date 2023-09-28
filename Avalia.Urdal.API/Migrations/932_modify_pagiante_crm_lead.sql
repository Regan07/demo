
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
	 SET @NextVisitFilterQuery = ' 
					WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)';

    -- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
    SELECT *,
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
        U.Name as ResponsibleName,
		lna.Id as NextAppointmentId,
		lna.Name as NextAppointmentName,
		lna.StartDate as NextAppointmentStartDate,
		DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.StartDate is null, NULL, lad.StartDate)) as NextVisitDate,
		CASE
		WHEN lna.StartDate = CAST(GETDATE() AS Date) THEN 1
			ELSE 0
		END AS IsAppointmentToday,
		CASE
				WHEN lna.StartDate = CAST(GETDATE() AS Date) THEN ''yellow''
				WHEN lna.StartDate < CAST(GETDATE() AS Date) THEN ''red''
				ELSE ''''
				END AS AppointmentColor,
		lna.StartAt as NextAppointmentStartAt,
		lna.EndAt as NextAppointmentEndAt
        FROM [dbo].[Customer] AS Customer
		OUTER APPLY
			(
				SELECT TOP 1 Appointment.Id, Appointment.Name, Appointment.StartDate, Appointment.StartAt, Appointment.EndAt
				FROM Appointment
				WHERE Appointment.CustomerId = [Customer].Id 
				AND Appointment.Status IN (SELECT CalendarMeetingState.Id FROM CalendarMeetingState WHERE CalendarMeetingState.Id = Appointment.Status AND (CalendarMeetingState.IsClosed is null Or CalendarMeetingState.IsClosed != 1))
				-- AND Appointment.StartDate >= CAST(GETDATE() As Date)
				ORDER BY Appointment.StartDate ASC
			) lna -- CUSTOMER NEXT APPOINTMENT
		OUTER APPLY
        (
			SELECT  TOP 1 ladForNextVisit.Id, ladForNextVisit.Name, ladForNextVisit.StartDate, ladForNextVisit.StartAt, ladForNextVisit.EndAt, Status
			FROM Appointment as ladForNextVisit
			LEFT JOIN CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = ladForNextVisit.Status
			WHERE ladForNextVisit.CustomerId = Customer.Id AND ladForNextVisit.StartDate <= CAST(GETDATE() As Date) AND AppointmentStatus.WillCalculateNextVisit = 1
			ORDER BY ladForNextVisit.StartDate DESC
        ) lad
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
        ' + @CommonSearchQuery + '
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
	'+ @NextVisitFilterQuery +') AS CustomersWithRowNumbers_2
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    '

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @contactType INT, @status INT, @responsibleIds varchar(MAX), @customerpriority INT, @nextVisitFrom datetime, @nextVisitTill datetime',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @contacttype, @status, @responsibleIds, @customerpriority, @nextVisitFrom, @nextVisitTill


    EXEC sp_recompile P_PaginateCustomers
END


GO


ALTER PROCEDURE [dbo].[P_PaginateLeads]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
	@statusIds varchar(MAX),
	@responsibleIds varchar(MAX),
	@appointmentFrom datetime,
	@appointmentTill datetime,
	@nextVisitFrom datetime,
	@nextVisitTill datetime
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
	DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CountQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX)
	DECLARE @NextVisitFilterQuery NVARCHAR(MAX)

	-- COMMON SEARCH QUERY
	 SET @CommonSearchQuery = ' 
					WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
							AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
							AND (@statusIds = '''' OR ([Lead].Status IN (SELECT value FROM OPENJSON(@statusIds)))) -- status filter
							AND (@responsibleIds = '''' OR ([Lead].Responsible IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- responsible filter
							AND ([Lead].Name LIKE ''%''+@search+''%''
								OR [Lead].OrganizationNumber LIKE ''%''+@search+''%''
								OR [Lead].CompanyFrom LIKE ''%''+@search+''%''
								OR [Lead].IndustryText LIKE ''%''+@search+''%'')
							';
	-- NEXT VISIT FILTER
	 SET @NextVisitFilterQuery = ' 
					WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)';


	-- QUERY TO RETURN RECORDS
	SET @SqlQuery = 'select * from (
			select *, ROW_NUMBER() OVER (ORDER BY OrganizationNumber ASC) AS RowNum
				from (
					(SELECT  DISTINCT 
						[Lead].*,
						us.Name as ResponsibleName,
						ls.Name as LeadStatus,
						ls.Color as StatusColor,
						lna.Id as NextAppointmentId,
						lna.Name as NextAppointmentName,
						lna.StartDate as NextAppointmentStartDate,
						DATEADD(WEEK, [Lead].IntervalVisit, IIF(lad.StartDate is null, NULL, lad.StartDate)) as NextVisitDate,
						lcon.ContactName,
						lcon.Phone_Dialcode as ContactDialCode,
						lcon.MobilePhone as ContactMobile,
						lcon.Email as ContactEmail,
						CASE
						WHEN lna.StartDate = CAST(GETDATE() AS Date) THEN 1
							ELSE 0
						END AS IsAppointmentToday,
						lna.StartAt as NextAppointmentStartAt,
						lna.EndAt as NextAppointmentEndAt,
						count(*) over() as Total 
						FROM [Lead]
						OUTER APPLY
						(
							SELECT  TOP 1 ldap.Id, ldap.Name, ldap.StartDate, ldap.StartAt, ldap.EndAt
							FROM Appointment as ldap
							WHERE ldap.LeadId = [Lead].Id AND ldap.StartDate >= CAST(GETDATE() As Date)
							ORDER BY ldap.StartDate ASC
						) lna -- LEAD NEXT APPOINTMENT
						OUTER APPLY
						(
							SELECT  TOP 1 ladForNextVisit.Id, ladForNextVisit.Name, ladForNextVisit.StartDate, ladForNextVisit.StartAt, ladForNextVisit.EndAt, Status
							FROM Appointment as ladForNextVisit
							LEFT JOIN CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = ladForNextVisit.Status
							WHERE ladForNextVisit.LeadId = [Lead].Id AND (ladForNextVisit.StartDate <= CAST(GETDATE() As Date)) AND AppointmentStatus.WillCalculateNextVisit = 1
							ORDER BY ladForNextVisit.StartDate DESC
						) lad -- LAST APPOINTMENT FOR CALCULATING THE NEXT VISIT
						OUTER APPLY
						(
							SELECT  TOP 1 lc.Id, CONCAT(lc.FirstName, '' '', lc.LastName) as ContactName, lc.Phone_Dialcode, lc.MobilePhone, lc.Email
							FROM LeadContact as lc
							WHERE lc.LeadId = [Lead].Id AND lc.IsMain = 1
						) lcon -- LEAD NEXT APPOINTMENT
						LEFT JOIN [User] AS us On us.Id = [Lead].[Responsible]
						LEFT JOIN LeadStatus AS ls On ls.Id = [Lead].[Status]
						LEFT JOIN Appointment AS a ON a.LeadId = [Lead].Id
						' + @CommonSearchQuery + '
					)) as Lead_Results_2
					' + @NextVisitFilterQuery +') as Lead_Results_3
					WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)';

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @statusIds varchar(MAX), @responsibleIds varchar(MAX), @appointmentFrom datetime, @appointmentTill datetime, @nextVisitFrom datetime, @nextVisitTill datetime',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @statusIds, @responsibleIds, @appointmentFrom, @appointmentTill, @nextVisitFrom, @nextVisitTill

	EXEC sp_recompile P_PaginateLeads
 
END