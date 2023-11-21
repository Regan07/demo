CREATE OR ALTER   PROCEDURE [dbo].[P_GetLeadPaginationTotalCount]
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
	SET NOCOUNT ON;

	SELECT count(*) FROM (
					(SELECT  DISTINCT 
						[Lead].Id,
						DATEADD(WEEK, [Lead].IntervalVisit, IIF(lad.StartDate is null, NULL, lad.StartDate)) as NextVisitDate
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
							SELECT  TOP 1 lc.Id, CONCAT(lc.FirstName, ' ', lc.LastName) as ContactName, lc.Phone_Dialcode, lc.MobilePhone, lc.Email
							FROM LeadContact as lc
							WHERE lc.LeadId = [Lead].Id AND lc.IsMain = 1
						) lcon -- LEAD NEXT APPOINTMENT
						LEFT JOIN [User] AS us On us.Id = [Lead].[Responsible]
						LEFT JOIN LeadStatus AS ls On ls.Id = [Lead].[Status]
						LEFT JOIN Appointment AS a ON a.LeadId = [Lead].Id
						LEFT JOIN LeadContact ON LeadContact.LeadId = [Lead].Id AND IsMain = 1
						LEFT JOIN (SELECT Note.LeadId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.LeadId) AS LeadLastNote ON Lead.Id = LeadLastNote.LeadId
						WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
							AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
							AND (@statusIds = '' OR ([Lead].Status IN (SELECT value FROM OPENJSON(@statusIds)))) -- status filter
							AND (@responsibleIds = '' OR ([Lead].Responsible IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- responsible filter
							AND ([Lead].Name LIKE '%'+@search+'%'
								OR [Lead].OrganizationNumber LIKE '%'+@search+'%'
								OR [Lead].CompanyFrom LIKE '%'+@search+'%'
								OR [Lead].IndustryText LIKE '%'+@search+'%'
								OR [Lead].Email LIKE '%'+@search+'%'
								OR [Lead].PostCode LIKE '%'+@search+'%'
								OR [Lead].City LIKE '%'+@search+'%'
								OR [Lead].Phone LIKE '%'+@search+'%'
								OR [Lead].Phone_Dialcode LIKE '%'+@search+'%'
								OR us.Name LIKE '%'+@search+'%'
								OR ls.Name LIKE '%'+@search+'%'
								OR ls.Color LIKE '%'+@search+'%'
								OR lna.Name LIKE '%'+@search+'%'
								OR ls.Name LIKE '%'+@search+'%'
								OR ls.Color LIKE '%'+@search+'%'
								OR lcon.ContactName LIKE '%'+@search+'%'
								OR lcon.Phone_Dialcode LIKE '%'+@search+'%'
								OR lcon.MobilePhone LIKE '%'+@search+'%'
								OR lcon.Email LIKE '%'+@search+'%'
								OR COALESCE(FORMAT(LeadLastNote.CreatedOn, 'dd.MM.yyyy HH:mm:ss'), null) LIKE '%' + @search + '%')
					)) as Lead_Results_2
					WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
		
	EXEC sp_recompile P_GetLeadPaginationTotalCount

END


GO


CREATE OR ALTER PROCEDURE [dbo].[P_PaginateLeads]  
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
								OR [Lead].IndustryText LIKE ''%''+@search+''%''
								OR [Lead].Email LIKE ''%''+@search+''%''
								OR [Lead].PostCode LIKE ''%''+@search+''%''
								OR [Lead].City LIKE ''%''+@search+''%''
								OR [Lead].Phone LIKE ''%''+@search+''%''
								OR [Lead].Phone_Dialcode LIKE ''%''+@search+''%''
								OR us.Name LIKE ''%''+@search+''%''
								OR ls.Name LIKE ''%''+@search+''%''
								OR ls.Color LIKE ''%''+@search+''%''
								OR lna.Name LIKE ''%''+@search+''%''
								OR ls.Name LIKE ''%''+@search+''%''
								OR ls.Color LIKE ''%''+@search+''%''
								OR lcon.ContactName LIKE ''%''+@search+''%''
								OR lcon.Phone_Dialcode LIKE ''%''+@search+''%''
								OR lcon.MobilePhone LIKE ''%''+@search+''%''
								OR lcon.Email LIKE ''%''+@search+''%''
								OR COALESCE(FORMAT(LeadLastNote.CreatedOn, ''dd.MM.yyyy HH:mm:ss''), null) LIKE ''%'' + @search + ''%'')
							';
	-- NEXT VISIT FILTER
	 SET @NextVisitFilterQuery = ' 
					WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)';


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
						[Lead].Phone_Dialcode,
						[Lead].Phone,
						[Lead].Address,
						[Lead].PostCode,
						[Lead].City,
						[Lead].NoOfEmployees,
						[Lead].CompanyFrom,
						[Lead].IndustryCode,
						[Lead].IndustryText,
						[Lead].Description,
						[Lead].CreatedOn,
						[Lead].CreatedBy,
						[Lead].UpdatedOn,
						[Lead].UpdatedBy,
						[Lead].IntervalVisit,
						[Lead].HadAnyMailSent,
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
						LeadContact.MobilePhone AS MainContactMobilePhone,
						LeadContact.Phone_Dialcode AS MainContactPhone_Dialcode,
						LeadContact.Email AS MainContactEmail,
						LeadLastNote.CreatedOn As LastNoteAddedAt,
						IIF([Lead].LastMailSentAt is not null, LastMailSentAt, IIF([Lead].HadAnyMailSent = 1, GETDATE(), Null)) AS LastMailSentAt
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
						LEFT JOIN LeadContact ON LeadContact.LeadId = [Lead].Id AND IsMain = 1
						LEFT JOIN (SELECT Note.LeadId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.LeadId) AS LeadLastNote ON Lead.Id = LeadLastNote.LeadId
						' + @CommonSearchQuery + '
					)) as Lead_Results_2
					' + @NextVisitFilterQuery +') as Lead_Results_3
					WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)';

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @statusIds varchar(MAX), @responsibleIds varchar(MAX), @appointmentFrom datetime, @appointmentTill datetime, @nextVisitFrom datetime, @nextVisitTill datetime',
                                    @offset, @limit, @search, @sortcolumn, @sortOrder, @statusIds, @responsibleIds, @appointmentFrom, @appointmentTill, @nextVisitFrom, @nextVisitTill

	EXEC sp_recompile P_PaginateLeads
 
END