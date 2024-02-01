ALTER  PROCEDURE [dbo].[P_GetLeadPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
	@statusIds varchar(MAX),
	@responsibleIds varchar(MAX),
	@secondaryResponsibleIds varchar(MAX),
	@appointmentFrom datetime,
	@appointmentTill datetime,
	@nextVisitFrom datetime,
	@nextVisitTill datetime,
	@zipfrom int,
	@zipto int,
	@cites varchar(max),
	@industryCodes varchar(max),
	@secondaryStatusIds varchar(MAX),
	@showRecordsByResponsibleFor int, -- 1-Primary or Secondary; 2-Primary; 3-Secondary
	@showAvailable bit, -- Show available - consider primary responsible alone
	@userId int,
	@showOnlyAvailable bit,
	@employeescountfrom int,
	@employeescounttill int,
	@lastUpdatedOnFrom datetime,
	@lastUpdatedOnTill datetime
AS
BEGIN


	IF OBJECT_ID('tempdb..#NextAppointments') IS NOT NULL
		DROP TABLE #NextAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #NextAppointments (LeadId INT, [Date] DATE);
	INSERT INTO #NextAppointments (LeadId, [Date])
		SELECT
			Lead.Id as LeadId,
			MAX(Appointment.StartDate) AS [Date]
		FROM
			Lead
		LEFT JOIN 
			Appointment ON Appointment.LeadId = Lead.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND AppointmentStatus.WillCalculateNextVisit = 1
			AND AppointmentStatus.IsClosed = 1
		GROUP BY
			Lead.Id;

	IF OBJECT_ID('tempdb..#UpcomingAppointments') IS NOT NULL
		DROP TABLE #UpcomingAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #UpcomingAppointments (LeadId INT, [Date] DATE, Id INT, [Status] int, [Type] int, StartAt varchar(100), EndAt varchar(100), [Name] varchar(255));
	INSERT INTO #UpcomingAppointments (LeadId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name])
	Select LeadId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name] from (SELECT
			Lead.Id AS LeadId,
			Appointment.Id AS Id,
			Appointment.Status AS [Status],
			Appointment.Type AS [Type],
			Appointment.StartAt AS StartAt,
			Appointment.EndAt AS EndAt,
			Appointment.StartDate AS [Date],
			Appointment.Name AS [Name],
			ROW_NUMBER() OVER (PARTITION BY Lead.Id ORDER BY Appointment.StartDate ASC) AS rn
		FROM
			Lead
		LEFT JOIN 
			Appointment ON Appointment.LeadId = Lead.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND (AppointmentStatus.IsClosed IS NULL OR AppointmentStatus.IsClosed != 1)) as results WHERE results.rn = 1;

		-- SET NOCOUNT ON added to prevent extra result sets from
		-- interfering with SELECT statements.
		SET NOCOUNT ON;

		SELECT count(*) FROM (
					(SELECT  DISTINCT 
						[Lead].Id,
						CONCAT_WS(' - ', NULLIF([Lead].IndustryCode, ''), NULLIF([Lead].IndustryText, '')) AS IndustryCodeWithText,
						DATEADD(WEEK, IIF([Lead].IntervalVisit is null, 0, [Lead].IntervalVisit), IIF(NextVisit.date is null, NULL, NextVisit.date)) as NextVisitDate
						FROM [Lead]
						OUTER APPLY
						(
							SELECT  TOP 1 lc.Id, CONCAT(lc.FirstName, ' ', lc.LastName) as ContactName, lc.Phone_Dialcode, lc.MobilePhone, lc.Email
							FROM LeadContact as lc
							WHERE lc.LeadId = [Lead].Id AND lc.IsMain = 1
						) lcon -- LEAD NEXT APPOINTMENT
						LEFT JOIN [User] AS us On us.Id = [Lead].[Responsible]
						LEFT JOIN [User] AS secondaryResponsible On secondaryResponsible.Id = [Lead].[SecondaryResponsibleId]
						LEFT JOIN LeadStatus AS ls On ls.Id = [Lead].[Status]
						LEFT JOIN LeadSecondaryStatus AS leadSecondaryStatus On leadSecondaryStatus.Id = [Lead].[SecondaryStatus]
						LEFT JOIN Appointment AS a ON a.LeadId = [Lead].Id
						LEFT JOIN LeadContact ON LeadContact.LeadId = [Lead].Id AND IsMain = 1
						LEFT JOIN #NextAppointments as NextVisit ON NextVisit.LeadId = Lead.Id
						LEFT JOIN #UpcomingAppointments as UpcomingAppointment ON UpcomingAppointment.LeadId = Lead.Id
						OUTER APPLY (SELECT TOP 1 Note.LeadId, Note.CreatedOn, Note.Content FROM Note WHERE Note.LeadId = Lead.Id ORDER BY Note.CreatedOn DESC) AS LeadLastNote
						OUTER APPLY (
							SELECT TOP 1 LeadHistory.LeadId, LeadHistory.CreatedOn, LeadHistory.OldStatus, oldLeadStatus.Name as OldStatusName, oldLeadStatus.Color as OldStatusColor FROM LeadHistory
							LEFT JOIN LeadStatus AS oldLeadStatus On oldLeadStatus.Id = LeadHistory.OldStatus
							WHERE [Type] = 'status_changed' AND LeadHistory.LeadId = [Lead].Id ORDER BY LeadHistory.CreatedOn DESC

						) AS LastStatusChangedHistory
						WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
							AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
							AND (@statusIds = '' OR ([Lead].Status IN (SELECT value FROM OPENJSON(@statusIds)))) -- status filter
							AND (@secondaryStatusIds = '' OR ([Lead].SecondaryStatus IN (SELECT value FROM OPENJSON(@secondaryStatusIds)))) -- status filter
							AND ((@lastUpdatedOnFrom = '1950-01-01 00:00:00' AND @lastUpdatedOnTill = '9999-01-01 00:00:00')
								OR
								([Lead].UpdatedOn >= CONVERT(DATETIME, @lastUpdatedOnFrom, 102) AND [Lead].UpdatedOn <= CONVERT(DATETIME, @lastUpdatedOnTill, 102)))
							AND 
							(
								(@showOnlyAvailable = 1 AND ([Lead].Responsible IS NULL OR [Lead].Responsible = 0))
								OR
								(@showOnlyAvailable = 0 AND
									(
										(
											@showRecordsByResponsibleFor = 0
											OR
											(@showRecordsByResponsibleFor = 1 AND ([Lead].Responsible = @userId OR [Lead].SecondaryResponsibleId = @userId))
											OR
											(@showRecordsByResponsibleFor = 2 AND [Lead].Responsible = @userId)
											OR
											(@showRecordsByResponsibleFor = 3 AND [Lead].SecondaryResponsibleId = @userId)
										)
										OR 
										(@showAvailable = 1 AND ([Lead].Responsible IS NULL OR [Lead].Responsible = 0))
									)
								)
							)
							AND (@responsibleIds = '' OR ([Lead].Responsible IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- primary responsible filter
							AND (@secondaryResponsibleIds = '' OR ([Lead].SecondaryResponsibleId IN (SELECT value FROM OPENJSON(@secondaryResponsibleIds)))) -- secondary responsible filter
							AND (@cites = '' OR ([Lead].City IN (SELECT value FROM OPENJSON(@cites))))
							AND ((@zipfrom = 0 AND @zipto = 0) OR 
								(@zipfrom > 0 AND @zipto > 0 AND TRY_CAST([Lead].PostCode as int) >= @zipfrom AND TRY_CAST([Lead].PostCode as int) <= @zipto) OR
								(@zipfrom > 0 AND @zipto = 0 AND TRY_CAST([Lead].PostCode as int) = @zipfrom) OR
								(@zipfrom = 0 AND @zipto > 0 AND TRY_CAST([Lead].PostCode as int) = @zipto))
							AND (
									(@employeescountfrom = 0 AND @employeescounttill = 0)
									OR
									(@employeescountfrom > 0 AND @employeescounttill > 0 AND [Lead].NoOfEmployees >= @employeescountfrom AND [Lead].NoOfEmployees <= @employeescounttill)
									OR
									(@employeescountfrom > 0 AND @employeescounttill = 0 AND [Lead].NoOfEmployees >= @employeescountfrom)
									OR
									(@employeescountfrom = 0 AND @employeescounttill > 0 AND [Lead].NoOfEmployees <= @employeescounttill)
								)
							AND ([Lead].Name LIKE '%'+@search+'%'
								OR [Lead].OrganizationNumber LIKE '%'+@search+'%'
								OR [Lead].CompanyFrom LIKE '%'+@search+'%'
								OR [Lead].IndustryText LIKE '%'+@search+'%'
								OR [Lead].IndustryCode LIKE '%'+@search+'%'
								OR [Lead].IntervalVisit LIKE '%'+@search+'%'
								OR [Lead].Email LIKE '%'+@search+'%'
								OR [Lead].PostCode LIKE '%'+@search+'%'
								OR [Lead].City LIKE '%'+@search+'%'
								OR [Lead].Phone LIKE '%'+@search+'%'
								OR [Lead].Phone_Dialcode LIKE '%'+@search+'%'
								OR [Lead].[Address] LIKE '%'+@search+'%'
								OR [Lead].NoOfEmployees LIKE '%'+@search+'%'
								OR COALESCE(FORMAT([Lead].UpdatedOn, 'dd.MM.yyyy HH:mm:ss'), null) LIKE '%' + @search + '%'
								OR us.Name LIKE '%'+@search+'%'
								OR secondaryResponsible.Name LIKE '%'+@search+'%'
								OR ls.Name LIKE '%'+@search+'%'
								OR UpcomingAppointment.Name LIKE '%'+@search+'%'
								OR leadSecondaryStatus.Name LIKE '%'+@search+'%'
								OR lcon.ContactName LIKE '%'+@search+'%'
								OR lcon.Phone_Dialcode LIKE '%'+@search+'%'
								OR lcon.MobilePhone LIKE '%'+@search+'%'
								OR lcon.Email LIKE '%'+@search+'%'
								OR LastStatusChangedHistory.OldStatusName LIKE '%'+@search+'%'
								OR COALESCE(FORMAT(LeadLastNote.CreatedOn, 'dd.MM.yyyy HH:mm:ss'), null) LIKE '%' + @search + '%')
					)) as Lead_Results_2
					WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
							AND (@industryCodes = '' OR (IndustryCodeWithText IN (SELECT value FROM OPENJSON(@industryCodes))))
		
	EXEC sp_recompile P_GetLeadPaginationTotalCount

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
	@secondaryResponsibleIds varchar(MAX),
	@appointmentFrom datetime,
	@appointmentTill datetime,
	@nextVisitFrom datetime,
	@nextVisitTill datetime,
	@zipfrom int,
	@zipto int,
	@cites varchar(MAX),
	@industryCodes varchar(max),
	@secondaryStatusIds varchar(MAX),
	@showRecordsByResponsibleFor int, -- 1-Primary or Secondary; 2-Primary; 3-Secondary
	@showAvailable bit, -- Show available - consider primary responsible alone
	@userId int,
	@showOnlyAvailable bit,
	@employeescountfrom int,
	@employeescounttill int,
	@lastUpdatedOnFrom datetime,
	@lastUpdatedOnTill datetime

AS  
BEGIN  

	IF OBJECT_ID('tempdb..#NextAppointments') IS NOT NULL
		DROP TABLE #NextAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #NextAppointments (LeadId INT, [Date] DATE);
	INSERT INTO #NextAppointments (LeadId, [Date])
		SELECT
			Lead.Id as LeadId,
			MAX(Appointment.StartDate) AS [Date]
		FROM
			Lead
		LEFT JOIN 
			Appointment ON Appointment.LeadId = Lead.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND AppointmentStatus.WillCalculateNextVisit = 1
			AND AppointmentStatus.IsClosed = 1
		GROUP BY
			Lead.Id;

	IF OBJECT_ID('tempdb..#UpcomingAppointments') IS NOT NULL
		DROP TABLE #UpcomingAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #UpcomingAppointments (LeadId INT, [Date] DATE, Id INT, [Status] int, [Type] int, StartAt varchar(100), EndAt varchar(100), [Name] varchar(255));
	INSERT INTO #UpcomingAppointments (LeadId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name])
	Select LeadId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name] from (SELECT
			Lead.Id AS LeadId,
			Appointment.Id AS Id,
			Appointment.Status AS [Status],
			Appointment.Type AS [Type],
			Appointment.StartAt AS StartAt,
			Appointment.EndAt AS EndAt,
			Appointment.StartDate AS [Date],
			Appointment.Name AS [Name],
			ROW_NUMBER() OVER (PARTITION BY Lead.Id ORDER BY Appointment.StartDate ASC) AS rn
		FROM
			Lead
		LEFT JOIN 
			Appointment ON Appointment.LeadId = Lead.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND (AppointmentStatus.IsClosed IS NULL OR AppointmentStatus.IsClosed != 1)) as results WHERE results.rn = 1;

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
							AND (@secondaryStatusIds = '''' OR ([Lead].SecondaryStatus IN (SELECT value FROM OPENJSON(@secondaryStatusIds)))) -- status filter
							AND ((@lastUpdatedOnFrom = ''1950-01-01 00:00:00'' AND @lastUpdatedOnTill = ''9999-01-01 00:00:00'')
								OR
								([Lead].UpdatedOn >= CONVERT(DATETIME, @lastUpdatedOnFrom, 102) AND [Lead].UpdatedOn <= CONVERT(DATETIME, @lastUpdatedOnTill, 102)))
							AND 
							(
								(@showOnlyAvailable = 1 AND ([Lead].Responsible IS NULL OR [Lead].Responsible = 0))
								OR
								(@showOnlyAvailable = 0 AND
									(
										(
											@showRecordsByResponsibleFor = 0
											OR
											(@showRecordsByResponsibleFor = 1 AND ([Lead].Responsible = @userId OR [Lead].SecondaryResponsibleId = @userId))
											OR
											(@showRecordsByResponsibleFor = 2 AND [Lead].Responsible = @userId)
											OR
											(@showRecordsByResponsibleFor = 3 AND [Lead].SecondaryResponsibleId = @userId)
										)
										OR 
										(@showAvailable = 1 AND ([Lead].Responsible IS NULL OR [Lead].Responsible = 0))
									)
								)
							)
							AND (@responsibleIds = '''' OR ([Lead].Responsible IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- primary responsible filter
							AND (@secondaryResponsibleIds = '''' OR ([Lead].SecondaryResponsibleId IN (SELECT value FROM OPENJSON(@secondaryResponsibleIds)))) -- secondary responsible filter
							AND (@cites = '''' OR ([Lead].City IN (SELECT value FROM OPENJSON(@cites))))
							AND ((@zipfrom = 0 AND @zipto = 0) OR 
								(@zipfrom > 0 AND @zipto > 0 AND TRY_CAST([Lead].PostCode as int) >= @zipfrom AND TRY_CAST([Lead].PostCode as int) <= @zipto) OR
								(@zipfrom > 0 AND @zipto = 0 AND TRY_CAST([Lead].PostCode as int) = @zipfrom) OR
								(@zipfrom = 0 AND @zipto > 0 AND TRY_CAST([Lead].PostCode as int) = @zipto))
							AND (
									(@employeescountfrom = 0 AND @employeescounttill = 0)
									OR
									(@employeescountfrom > 0 AND @employeescounttill > 0 AND [Lead].NoOfEmployees >= @employeescountfrom AND [Lead].NoOfEmployees <= @employeescounttill)
									OR
									(@employeescountfrom > 0 AND @employeescounttill = 0 AND [Lead].NoOfEmployees >= @employeescountfrom)
									OR
									(@employeescountfrom = 0 AND @employeescounttill > 0 AND [Lead].NoOfEmployees <= @employeescounttill)
								)
							AND ([Lead].Name LIKE ''%''+@search+''%''
								OR [Lead].OrganizationNumber LIKE ''%''+@search+''%''
								OR [Lead].CompanyFrom LIKE ''%''+@search+''%''
								OR [Lead].IndustryText LIKE ''%''+@search+''%''
								OR [Lead].IndustryCode LIKE ''%''+@search+''%''
								OR [Lead].IntervalVisit LIKE ''%''+@search+''%''
								OR [Lead].Email LIKE ''%''+@search+''%''
								OR [Lead].PostCode LIKE ''%''+@search+''%''
								OR [Lead].City LIKE ''%''+@search+''%''
								OR [Lead].Phone LIKE ''%''+@search+''%''
								OR [Lead].Phone_Dialcode LIKE ''%''+@search+''%''
								OR [Lead].Address LIKE ''%''+@search+''%''
								OR [Lead].NoOfEmployees LIKE ''%''+@search+''%''
								OR COALESCE(FORMAT([Lead].UpdatedOn, ''dd.MM.yyyy HH:mm:ss''), null) LIKE ''%'' + @search + ''%''
								OR us.Name LIKE ''%''+@search+''%''
								OR secondaryResponsible.Name LIKE ''%''+@search+''%''
								OR ls.Name LIKE ''%''+@search+''%''
								OR UpcomingAppointment.Name LIKE ''%''+@search+''%''
								OR leadSecondaryStatus.Name LIKE ''%''+@search+''%''
								OR lcon.ContactName LIKE ''%''+@search+''%''
								OR lcon.Phone_Dialcode LIKE ''%''+@search+''%''
								OR lcon.MobilePhone LIKE ''%''+@search+''%''
								OR lcon.Email LIKE ''%''+@search+''%''
								OR LastStatusChangedHistory.OldStatusName LIKE ''%''+@search+''%''
								OR COALESCE(FORMAT(LeadLastNote.CreatedOn, ''dd.MM.yyyy HH:mm:ss''), null) LIKE ''%'' + @search + ''%'')
							';
	-- NEXT VISIT FILTER
	 SET @NextVisitFilterQuery = ' 
					WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
							AND (@industryCodes = '''' OR (IndustryCodeWithText IN (SELECT value FROM OPENJSON(@industryCodes))))';


	-- QUERY TO RETURN RECORDS
	SET @SqlQuery = 'select * from (
			select *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum
				from (
					(SELECT  DISTINCT 
						[Lead].Id,
						[Lead].Name,
						[Lead].OrganizationNumber,
						[Lead].Responsible,
						[Lead].Email,
						[Lead].Status,
						[Lead].SecondaryStatus,
						[Lead].Phone_Dialcode,
						[Lead].Phone,
						[Lead].Address,
						[Lead].PostCode,
						[Lead].City,
						[Lead].NoOfEmployees,
						[Lead].CompanyFrom,
						[Lead].IndustryCode,
						[Lead].IndustryText,
						CONCAT_WS('' - '', NULLIF([Lead].IndustryCode, ''''), NULLIF([Lead].IndustryText, '''')) AS IndustryCodeWithText,
						[Lead].Description,
						[Lead].CreatedOn,
						[Lead].CreatedBy,
						[Lead].UpdatedOn,
						[Lead].UpdatedBy,
						[Lead].IntervalVisit,
						[Lead].HadAnyMailSent,
						[Lead].SecondaryResponsibleId,
						ISNULL(us.Name, ''TILGJENGELIG'') as ResponsibleName,
						secondaryResponsible.Name as SecondaryResponsibleName,
						ls.Name as LeadStatus,
						ls.Color as StatusColor,
						leadSecondaryStatus.Name as Secondary_Status_Name,
						leadSecondaryStatus.Color as Secondary_Status_Color,
						DATEADD(WEEK, IIF([Lead].IntervalVisit is null, 0, [Lead].IntervalVisit), IIF(NextVisit.date is null, NULL, NextVisit.date)) as NextVisitDate,
						
						lcon.ContactName,
						lcon.Phone_Dialcode as ContactDialCode,
						lcon.MobilePhone as ContactMobile,
						lcon.Email as ContactEmail,

						UpcomingAppointment.Id as NextAppointmentId,
						UpcomingAppointment.Name as NextAppointmentName,
						UpcomingAppointment.[Status] as NextAppointmentStatus,
						UpcomingAppointment.[Date] as NextAppointmentStartDate,
						CASE
								WHEN UpcomingAppointment.[Date] = CAST(GETDATE() AS Date) THEN ''yellow''
								WHEN UpcomingAppointment.[Date] < CAST(GETDATE() AS Date) THEN ''red''
								ELSE ''''
								END AS AppointmentColor,
						UpcomingAppointment.StartAt as NextAppointmentStartAt,
						UpcomingAppointment.EndAt as NextAppointmentEndAt,

						LeadLastNote.CreatedOn As LastNoteAddedAt,
						LeadLastNote.Content As LeadNoteContent,
						LastStatusChangedHistory.OldStatusName as OldStatusName,
						LastStatusChangedHistory.OldStatusColor as OldStatusColor,

						IIF([Lead].LastMailSentAt is not null, LastMailSentAt, IIF([Lead].HadAnyMailSent = 1, GETDATE(), Null)) AS LastMailSentAt
						FROM [Lead]
						OUTER APPLY
						(
							SELECT  TOP 1 lc.Id, CONCAT(lc.FirstName, '' '', lc.LastName) as ContactName, lc.Phone_Dialcode, lc.MobilePhone, lc.Email
							FROM LeadContact as lc
							WHERE lc.LeadId = [Lead].Id AND lc.IsMain = 1
						) lcon -- LEAD NEXT APPOINTMENT
						LEFT JOIN [User] AS us On us.Id = [Lead].[Responsible]
						LEFT JOIN [User] AS secondaryResponsible On secondaryResponsible.Id = [Lead].[SecondaryResponsibleId]
						LEFT JOIN LeadStatus AS ls On ls.Id = [Lead].[Status]
						LEFT JOIN LeadSecondaryStatus AS leadSecondaryStatus On leadSecondaryStatus.Id = [Lead].[SecondaryStatus]
						LEFT JOIN Appointment AS a ON a.LeadId = [Lead].Id
						LEFT JOIN LeadContact ON LeadContact.LeadId = [Lead].Id AND IsMain = 1
						LEFT JOIN #NextAppointments as NextVisit ON NextVisit.LeadId = Lead.Id
						LEFT JOIN #UpcomingAppointments as UpcomingAppointment ON UpcomingAppointment.LeadId = Lead.Id
						OUTER APPLY (SELECT TOP 1 Note.LeadId, Note.CreatedOn, Note.Content FROM Note WHERE Note.LeadId = Lead.Id ORDER BY Note.CreatedOn DESC) AS LeadLastNote
						OUTER APPLY (
							SELECT TOP 1 LeadHistory.LeadId, LeadHistory.CreatedOn, LeadHistory.OldStatus, oldLeadStatus.Name as OldStatusName, oldLeadStatus.Color as OldStatusColor FROM LeadHistory
							LEFT JOIN LeadStatus AS oldLeadStatus On oldLeadStatus.Id = LeadHistory.OldStatus
							WHERE [Type] = ''status_changed'' AND LeadHistory.LeadId = [Lead].Id ORDER BY LeadHistory.CreatedOn DESC

						) AS LastStatusChangedHistory
						' + @CommonSearchQuery + '
					)) as Lead_Results_2
					' + @NextVisitFilterQuery +') as Lead_Results_3
					WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)';

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @statusIds varchar(MAX), @responsibleIds varchar(MAX), @appointmentFrom datetime, @appointmentTill datetime, @nextVisitFrom datetime, @nextVisitTill datetime, @secondaryResponsibleIds varchar(MAX),
									@zipfrom int, @zipto int, @cites varchar(max), @industryCodes varchar(max),@secondaryStatusIds varchar(MAX), @showRecordsByResponsibleFor int, @showAvailable bit, @userId int, @showOnlyAvailable bit, @employeescountfrom int, @employeescounttill int, @lastUpdatedOnFrom datetime, @lastUpdatedOnTill datetime',
                                    @offset, @limit, @search, @sortcolumn, @sortOrder, @statusIds, @responsibleIds, @appointmentFrom, @appointmentTill, @nextVisitFrom, @nextVisitTill, @secondaryResponsibleIds,
									@zipfrom, @zipto, @cites, @industryCodes, @secondaryStatusIds, @showRecordsByResponsibleFor, @showAvailable, @userId,
									@showOnlyAvailable, @employeescountfrom, @employeescounttill, @lastUpdatedOnFrom, @lastUpdatedOnTill

	EXEC sp_recompile P_PaginateLeads
 
END