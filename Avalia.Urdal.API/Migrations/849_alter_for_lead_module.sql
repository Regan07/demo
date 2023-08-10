ALTER   PROCEDURE [dbo].[P_PaginateAppointments]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadIds varchar(max),
	@customerIds varchar(max),
	@orderIds varchar(max),
	@typeIds varchar(max),
	@statusIds varchar(MAX)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  

	WITH Records AS
    (SELECT  
        ap.*,
		[Customer].Name AS Customer_Name,
		ct.Name as TypeName,
		ct.ShortName as TypeShortName,
		cs.Name as StatusName,
		cs.ShortName as StatusShortName,
		IIF(@statusIds = '', 0, ct.Id) AS StatusFilter,
		IIF(@typeIds = '', 0, cs.Id) AS TypeFilter,
		IIF(@orderIds = '', 0, o.Id) AS OrderFilter,
		IIF(@leadIds = '', 0, [Lead].Id) AS LeadFilter,
		IIF(@customerIds = '', 0, apcu.Id) AS CustomerFilter
        FROM Appointment AS ap
		LEFT JOIN [Order] AS o On o.Id = ap.OrderId
		LEFT JOIN [Customer] On Customer.Id = o.CustomerId
		LEFT JOIN [Lead] On [Lead].Id = ap.LeadId
		LEFT JOIN [Customer] AS apcu On apcu.Id = ap.CustomerId
		LEFT JOIN CalendarMeetingType AS ct On ct.Id = ap.[Type]
		LEFT JOIN CalendarMeetingState AS cs On cs.Id = ap.[Status])
	
	SELECT *, 
		count(*) over() as Total From Records WHERE
		(StatusFilter IN (SELECT * FROM [dbo].SplitString(@statusIds, ','))) 
		AND
		(TypeFilter IN (SELECT * FROM [dbo].SplitString(@typeIds, ','))) 
		AND
		(OrderFilter IN (SELECT * FROM [dbo].SplitString(@orderIds, ',')))
		AND
		(LeadFilter IN (SELECT * FROM [dbo].SplitString(@leadIds, ','))) 
		AND
		(CustomerFilter IN (SELECT * FROM [dbo].SplitString(@customerIds, ','))) 
		AND
		( 
			Id LIKE '%'+@search+'%'
			OR Name LIKE '%'+@search+'%'
			OR StartDate = @search
			OR Email LIKE '%'+@search+'%'
			OR Customer_Name LIKE '%'+@search+'%'
		)
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
		CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
		CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC, 
		CASE WHEN @sortcolumn = 'startat' AND @order = 0 THEN StartAt END ASC,  
		CASE WHEN @sortcolumn = 'startat' AND @order = 1 THEN StartAt END DESC, 
		CASE WHEN @sortcolumn = 'endat' AND @order = 0 THEN EndAt END ASC,  
		CASE WHEN @sortcolumn = 'endat' AND @order = 1 THEN EndAt END DESC, 
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN Email END DESC,
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,  
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
		CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,  
		CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO

ALTER TABLE [Lead]
DROP COLUMN Contact_Id;

GO

ALTER TABLE [Note]
	Add AppointmentId int;

GO

ALTER TABLE [Lead]
	Add IntervalVisit int;

GO

ALTER TABLE [Customer]
	Add IntervalVisit int;

GO

ALTER PROCEDURE [dbo].[P_PaginateLeads]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@statusIds varchar(MAX),
	@appointmentFrom datetime,
	@appointmentTill datetime
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  DISTINCT 
        ld.*,
		us.Name as ResponsibleName,
		ls.Name as LeadStatus,
		ls.Color as StatusColor,
		lna.Id as NextAppointmentId,
		lna.Name as NextAppointmentName,
		lna.StartDate as NextAppointmentStartDate,
		DATEADD(MONTH, ld.IntervalVisit, IIF(lad.StartDate is null, GETDATE(), lad.StartDate)) as NextVisitDate,
		lcon.ContactName,
		lcon.Phone_Dialcode as ContactDialCode,
		lcon.MobilePhone as ContactMobile,
		CASE
		WHEN lna.StartDate = CAST(GETDATE() AS Date) THEN 1
			ELSE 0
		END AS IsAppointmentToday,
		lna.StartAt as NextAppointmentStartAt,
		lna.EndAt as NextAppointmentEndAt,
		IIF(@statusIds = '', 0, ls.Id) AS StatusFilter
        FROM [Lead] AS ld
		OUTER APPLY
        (
			SELECT  TOP 1 ldap.Id, ldap.Name, ldap.StartDate, ldap.StartAt, ldap.EndAt
			FROM Appointment as ldap
			WHERE ldap.LeadId = ld.Id AND ldap.StartDate >= CAST(GETDATE() As Date)
			ORDER BY ldap.StartDate ASC
        ) lna -- LEAD NEXT APPOINTMENT
		OUTER APPLY
        (
			SELECT  TOP 1 ladForNextVisit.Id, ladForNextVisit.Name, ladForNextVisit.StartDate, ladForNextVisit.StartAt, ladForNextVisit.EndAt
			FROM Appointment as ladForNextVisit
			WHERE ladForNextVisit.LeadId = ld.Id AND ladForNextVisit.StartDate < CAST(GETDATE() As Date)
			ORDER BY ladForNextVisit.StartDate DESC
        ) lad -- LAST APPOINTMENT FOR CALCULATING THE NEXT VISIT
		OUTER APPLY
        (
			SELECT  TOP 1 lc.Id, CONCAT(lc.FirstName, ' ', lc.LastName) as ContactName, lc.Phone_Dialcode, lc.MobilePhone
			FROM LeadContact as lc
			WHERE lc.LeadId = ld.Id AND lc.IsMain = 1
        ) lcon -- LEAD NEXT APPOINTMENT
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status]
		LEFT JOIN Appointment AS a ON a.LeadId = ld.Id
		WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
			AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
		)
	
	SELECT *, count(*) over() as Total From Records WHERE
		(StatusFilter IN (SELECT * FROM [dbo].SplitString(@statusIds, ','))) 
		AND
		( 
			Name LIKE '%'+@search+'%'
			OR OrganizationNumber LIKE '%'+@search+'%'
			OR CompanyFrom LIKE '%'+@search+'%'
			OR IndustryText LIKE '%'+@search+'%'
		)
		ORDER BY 
		CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
		CASE WHEN @sortcolumn = 'organizationnumber' AND @order = 0 THEN OrganizationNumber END ASC,  
		CASE WHEN @sortcolumn = 'organizationnumber' AND @order = 1 THEN OrganizationNumber END DESC, 
		CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,  
		CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC, 
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN Email END DESC,
		CASE WHEN @sortcolumn = 'leadstatus' AND @order = 0 THEN [Status] END ASC,  
		CASE WHEN @sortcolumn = 'leadstatus' AND @order = 1 THEN [Status] END DESC,
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 0 THEN CompanyFrom END ASC,  
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 1 THEN CompanyFrom END DESC,
		CASE WHEN @sortcolumn = 'nextappointmentstartdate' AND @order = 0 THEN NextAppointmentStartDate END ASC,  
		CASE WHEN @sortcolumn = 'nextappointmentstartdate' AND @order = 1 THEN NextAppointmentStartDate END DESC,
		CASE WHEN @sortcolumn = 'nextvisitdate' AND @order = 0 THEN NextVisitDate END ASC,  
		CASE WHEN @sortcolumn = 'nextvisitdate' AND @order = 1 THEN NextVisitDate END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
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
	@responsibleId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CountQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX)

    -- COMMON SEARCH QUERY
    SET @CommonSearchQuery = '
    WHERE ((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
            AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
			AND ((@responsibleId = 0) OR (@responsibleId = Customer.ResponsibleId))
            AND ((@customerpriority = 0) OR (@customerpriority = Customer.Priority))
            AND (Customer.Name LIKE ''%'' + @search + ''%''
           OR Customer.Email LIKE ''%'' + @search + ''%''
           OR Customer.Phone LIKE ''%'' + @search + ''%''
           OR Customer.Website LIKE ''%'' + @search + ''%''
           OR Customer.OrganizationNumber LIKE ''%'' + @search + ''%''
           OR Customer.Industry LIKE ''%'' + @search + ''%''
           OR U.Name LIKE ''%'' + @search + ''%'')
    '
    -- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
    SELECT *
        FROM  ( SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
        SELECT  Customer.*,
        U.Name as ResponsibleName,
		DATEADD(MONTH, Customer.IntervalVisit, IIF(lad.StartDate is null, GETDATE(), lad.StartDate)) as NextVisitDate
        FROM [dbo].[Customer] AS Customer
		OUTER APPLY
        (
			SELECT  TOP 1 ladForNextVisit.Id, ladForNextVisit.Name, ladForNextVisit.StartDate, ladForNextVisit.StartAt, ladForNextVisit.EndAt
			FROM Appointment as ladForNextVisit
			WHERE ladForNextVisit.CustomerId = Customer.Id AND ladForNextVisit.StartDate <= CAST(GETDATE() As Date)
			ORDER BY ladForNextVisit.StartDate DESC
        ) lad
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
        ' + @CommonSearchQuery + '
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers) AS CustomersWithRowNumbers_2
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    '

    --QUERY TO GET TOTAL COUNT
    SET @CountQuery = '  
        SELECT COUNT(*) AS Total
        FROM [dbo].[Customer] AS Customer
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
        ' + @CommonSearchQuery

 

    SET @SqlQuery = @SqlQuery + '; ' + @CountQuery
    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @contactType INT, @status INT, @responsibleId INT, @customerpriority INT',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @contacttype, @status, @responsibleId, @customerpriority
END

GO

ALTER TABLE [LeadHistory]
	Add Type varchar(10),
		Content varchar(max);

GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
	VALUES ('Mail templates', 'Mail templates', 'Mail templates', 'Mail templates', 1, '/mail_templates', 'mail_template', 'mdi-email-newsletter', 25, 0, 0, 1)

GO

CREATE TABLE [dbo].[MailTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](255) NOT NULL,
	[Subject] [varchar](255) NULL,
	[Body] [varchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedOn] datetime NOT NULL,
	[CreatedBy] int NOT NULL,
	[UpdatedOn] datetime NOT NULL,
	[UpdatedBy] int NOT NULL
 CONSTRAINT [PK_MailTemplate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[MailSentHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ModuleId] int NOT NULL,
	[RecordId] int NOT NULL,
	[FromAddress] varchar(255) NULL,
	[To] [varchar](max) NULL,
	[Cc] [varchar](max) NULL,
	[Bcc] [varchar](max) NULL,
	[Subject] [varchar](255) NULL,
	[Body] [varchar](max) NULL,
	[SentOn] datetime NOT NULL,
	[SentBy] int NOT NULL
 CONSTRAINT [PK_MailSentHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [LeadHistory]
	Add MailSentId int;

GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'actions') WHERE Module = 'crm_list'

GO

ALTER PROCEDURE [dbo].[P_PaginateLeads]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@statusIds varchar(MAX),
	@appointmentFrom datetime,
	@appointmentTill datetime
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  DISTINCT 
        ld.*,
		us.Name as ResponsibleName,
		ls.Name as LeadStatus,
		ls.Color as StatusColor,
		lna.Id as NextAppointmentId,
		lna.Name as NextAppointmentName,
		lna.StartDate as NextAppointmentStartDate,
		DATEADD(MONTH, ld.IntervalVisit, IIF(lad.StartDate is null, GETDATE(), lad.StartDate)) as NextVisitDate,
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
		IIF(@statusIds = '', 0, ls.Id) AS StatusFilter
        FROM [Lead] AS ld
		OUTER APPLY
        (
			SELECT  TOP 1 ldap.Id, ldap.Name, ldap.StartDate, ldap.StartAt, ldap.EndAt
			FROM Appointment as ldap
			WHERE ldap.LeadId = ld.Id AND ldap.StartDate >= CAST(GETDATE() As Date)
			ORDER BY ldap.StartDate ASC
        ) lna -- LEAD NEXT APPOINTMENT
		OUTER APPLY
        (
			SELECT  TOP 1 ladForNextVisit.Id, ladForNextVisit.Name, ladForNextVisit.StartDate, ladForNextVisit.StartAt, ladForNextVisit.EndAt
			FROM Appointment as ladForNextVisit
			WHERE ladForNextVisit.LeadId = ld.Id AND ladForNextVisit.StartDate <= CAST(GETDATE() As Date)
			ORDER BY ladForNextVisit.StartDate DESC
        ) lad -- LAST APPOINTMENT FOR CALCULATING THE NEXT VISIT
		OUTER APPLY
        (
			SELECT  TOP 1 lc.Id, CONCAT(lc.FirstName, ' ', lc.LastName) as ContactName, lc.Phone_Dialcode, lc.MobilePhone, lc.Email
			FROM LeadContact as lc
			WHERE lc.LeadId = ld.Id AND lc.IsMain = 1
        ) lcon -- LEAD NEXT APPOINTMENT
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status]
		LEFT JOIN Appointment AS a ON a.LeadId = ld.Id
		WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
			AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
		)
	
	SELECT *, count(*) over() as Total From Records WHERE
		(StatusFilter IN (SELECT * FROM [dbo].SplitString(@statusIds, ','))) 
		AND
		( 
			Name LIKE '%'+@search+'%'
			OR OrganizationNumber LIKE '%'+@search+'%'
			OR CompanyFrom LIKE '%'+@search+'%'
			OR IndustryText LIKE '%'+@search+'%'
		)
		ORDER BY 
		CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
		CASE WHEN @sortcolumn = 'organizationnumber' AND @order = 0 THEN OrganizationNumber END ASC,  
		CASE WHEN @sortcolumn = 'organizationnumber' AND @order = 1 THEN OrganizationNumber END DESC, 
		CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,  
		CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC, 
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN Email END DESC,
		CASE WHEN @sortcolumn = 'leadstatus' AND @order = 0 THEN [Status] END ASC,  
		CASE WHEN @sortcolumn = 'leadstatus' AND @order = 1 THEN [Status] END DESC,
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 0 THEN CompanyFrom END ASC,  
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 1 THEN CompanyFrom END DESC,
		CASE WHEN @sortcolumn = 'nextappointmentstartdate' AND @order = 0 THEN NextAppointmentStartDate END ASC,  
		CASE WHEN @sortcolumn = 'nextappointmentstartdate' AND @order = 1 THEN NextAppointmentStartDate END DESC,
		CASE WHEN @sortcolumn = 'nextvisitdate' AND @order = 0 THEN NextVisitDate END ASC,  
		CASE WHEN @sortcolumn = 'nextvisitdate' AND @order = 1 THEN NextVisitDate END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO

CREATE TABLE [dbo].[CustomerHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NOT NULL,
	[Comments] [varchar](max) NULL,
	[CreatedOn] [datetime] NULL,
	[CreatedBy] [int] NULL,
	[Type] [varchar](10) NULL,
	[Content] [varchar](max) NULL,
	[MailSentId] [int] NULL,
 CONSTRAINT [PK_CustomerHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Dashboard', 'Dashboard', 1, '/dashboard', 'dashboard', 'mdi-view-dashboard-edit-outline', 1, 1, 0, 0, 'Dashaboard', 'Dashaboard')

GO

  UPDATE WebPage set Order_No = 2 where  Path = '/orders?type=1' 
  UPDATE WebPage set Order_No = 7 where  ModuleId = 'hse_documents' 