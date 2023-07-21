CREATE TABLE [dbo].[Lead](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[OrganizationNumber] varchar(50),
	[Responsible] int,
	[Email] [varchar](255),
	[Status] int,
	[Phone_Dialcode] varchar(50),
	[Phone] varchar(50),
	[Address] varchar(255),
	[PostCode] varchar(25),
	[City] varchar(100),
	[NoOfEmployees] int,
	[CompanyFrom] varchar(50),
	[IndustryCode] varchar(100),
	[IndustryText] varchar(max),
	[Description] varchar(max),
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int
 CONSTRAINT [PK_Lead] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[LeadStatus](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Color] [varchar](50),
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_LeadStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[LeadAppointmentOutcome](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_LeadAppointmentOutcome] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Note](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LeadId] int,
	[Date] datetime,
	[Content] [varchar](max),
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int
 CONSTRAINT [PK_Note] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE Appointment
	ADD LeadId int, OutcomeId int, OutcomeComments varchar(MAX)

GO

CREATE PROCEDURE [dbo].[P_PaginateLeads]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@statusIds varchar(MAX)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        ld.*,
		us.Name as ResponsibleName,
		ls.Name as LeadStatus,
		count(ld.Id) over() as Total,
		IIF(@statusIds = '', 0, ls.Id) AS StatusFilter
        FROM [Lead] AS ld
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status])
	
	SELECT *  From Records WHERE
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
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 1 THEN CompanyFrom END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO

CREATE TABLE [dbo].[LeadHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LeadId] int NOT NULL,
	[OldStatus] int,
	[NewStatus] int,
	[Comments] [varchar](MAX),
	[CreatedOn] datetime,
	[CreatedBy] int
 CONSTRAINT [PK_LeadHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE PROCEDURE [dbo].[P_PaginateNotes]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        nt.*,
		cb.Name as CreatedByName,
		ub.Name as UpdatedByName,
		count(nt.Id) over() as Total
        FROM [Note] AS nt
		LEFT JOIN [User] AS cb On cb.Id = nt.CreatedBy
		LEFT JOIN [User] AS ub On ub.Id = nt.UpdatedBy
		WHERE @leadId = 0 OR @leadId = nt.LeadId)
	
	SELECT *  From Records
	Order by Records.UpdatedOn DESC
	offset @offset rows  
	FETCH NEXT @limit rows only
END

GO

ALTER   PROCEDURE [dbo].[P_PaginateAppointments]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadIds varchar(max),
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
		count(ap.Id) over() as Total,
		IIF(@statusIds = '', 0, ct.Id) AS StatusFilter,
		IIF(@typeIds = '', 0, cs.Id) AS TypeFilter,
		IIF(@orderIds = '', 0, o.Id) AS OrderFilter,
		IIF(@leadIds = '', 0, [Lead].Id) AS LeadFilter
        FROM Appointment AS ap
		LEFT JOIN [Order] AS o On o.Id = ap.OrderId
		LEFT JOIN [Customer] On Customer.Id = o.CustomerId
		LEFT JOIN [Lead] On [Lead].Id = ap.LeadId
		LEFT JOIN CalendarMeetingType AS ct On ct.Id = ap.[Type]
		LEFT JOIN CalendarMeetingState AS cs On cs.Id = ap.[Status])
	
	SELECT *  From Records WHERE
		(StatusFilter IN (SELECT * FROM [dbo].SplitString(@statusIds, ','))) 
		AND
		(TypeFilter IN (SELECT * FROM [dbo].SplitString(@typeIds, ','))) 
		AND
		(OrderFilter IN (SELECT * FROM [dbo].SplitString(@orderIds, ',')))
		AND
		(LeadFilter IN (SELECT * FROM [dbo].SplitString(@leadIds, ','))) 
		AND
		( 
			Id LIKE '%'+@search+'%'
			OR Name LIKE '%'+@search+'%'
			OR StartDate LIKE '%'+@search+'%'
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
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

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
    (SELECT  
        ld.*,
		us.Name as ResponsibleName,
		ls.Name as LeadStatus,
		count(ld.Id) over() as Total,
		IIF(@statusIds = '', 0, ls.Id) AS StatusFilter
        FROM [Lead] AS ld
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status]
		WHERE ld.Id IN (
			SELECT LeadId
			FROM Appointment
			WHERE ((@appointmentFrom = '1950-01-01 00:00:00' AND @appointmentTill = '9999-01-01 00:00:00') OR Appointment.StartDate >= @appointmentFrom AND Appointment.StartDate <= @appointmentTill)
		)
	)
	
	SELECT *  From Records WHERE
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
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 1 THEN CompanyFrom END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO
ALTER TABLE Appointment
	ADD CustomerId int

GO

ALTER TABLE [Note]
	ADD CustomerId int
GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES ('My customers', 'My customers', 1, '/customers/my', 'my_customers', 'mdi-card-account-details-star', 8, 1, 0, 0, 'My customers', 'My customers')
GO

UPDATE [WebPage] set Path = '/customers/all' where ModuleId = 'customers' AND Is_Mobile_Page = 1
GO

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
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END
GO

ALTER  PROCEDURE [dbo].[P_PaginateCustomers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @contacttype int,  
    @status int,
	@responsibleId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  

 

    SELECT  
       [Customer].*,
       Responsible.Name AS ResponsibleName,
        count([Customer].Id) over() as Total
        FROM [Customer]  
        LEFT JOIN [User] as Responsible ON [Customer].ResponsibleId = Responsible.Id
        WHERE 
        (
            ((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
            AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
			AND (@responsibleId = 0 OR @responsibleId = Customer.ResponsibleId)
            AND (  
                [Customer].Name LIKE '%'+@search+'%'  
                OR Custom_Number LIKE '%'+@search+'%'  
                OR Phone LIKE '%'+@search+'%'  
                OR [Customer].Email LIKE '%'+@search+'%'  
                OR [Customer].City LIKE '%'+@search+'%'  
                OR [Customer].Country LIKE '%'+@search+'%'  
                OR Responsible.Name LIKE '%'+@search+'%'  
                OR [Customer].Address LIKE '%'+@search+'%'  
                OR [Customer].PostCode LIKE '%'+@search+'%')
        )
        ORDER BY  
        CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN [Customer].Name END ASC,  
        CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN [Customer].Name END DESC,  
        CASE WHEN @sortcolumn = 'custom_number' AND @order = 0 THEN Custom_Number END ASC,  
        CASE WHEN @sortcolumn = 'custom_number' AND @order = 1 THEN Custom_Number END DESC,  
        CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN [Customer].Name END ASC,  
        CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN [Customer].Name END DESC,  
        CASE WHEN @sortcolumn = 'phone' AND @order = 0 THEN Phone END ASC,  
        CASE WHEN @sortcolumn = 'phone' AND @order = 1 THEN Phone END DESC,  
        CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN [Customer].Email END ASC,  
        CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN [Customer].Email END DESC,  
        CASE WHEN @sortcolumn = 'postcode' AND @order = 0 THEN PostCode END ASC,  
        CASE WHEN @sortcolumn = 'postcode' AND @order = 1 THEN PostCode END DESC,
        CASE WHEN @sortcolumn = 'city' AND @order = 0 THEN [Customer].City END ASC,  
        CASE WHEN @sortcolumn = 'city' AND @order = 1 THEN [Customer].City END DESC,  
        CASE WHEN @sortcolumn = 'country' AND @order = 0 THEN [Customer].Country END ASC,  
        CASE WHEN @sortcolumn = 'country' AND @order = 1 THEN [Customer].Country END DESC, 
        CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN Responsible.Name END ASC,  
        CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN Responsible.Name END DESC, 
        CASE WHEN @sortcolumn = 'issupplier' AND @order = 0 THEN IsSupplier END ASC,  
        CASE WHEN @sortcolumn = 'issupplier' AND @order = 1 THEN IsSupplier END DESC  
        offset @offset rows  
        FETCH NEXT @limit rows only
	EXEC sp_recompile [P_PaginateCustomers]
END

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
		count(ld.Id) over() as Total,
		IIF(@statusIds = '', 0, ls.Id) AS StatusFilter
        FROM [Lead] AS ld
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status]
		LEFT JOIN Appointment AS a ON a.LeadId = ld.Id
		WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
			AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
		)
	
	SELECT *  From Records WHERE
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
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 1 THEN CompanyFrom END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO
ALTER PROCEDURE [dbo].[P_PaginateNotes]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadId int,
	@customerId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        nt.*,
		cb.Name as CreatedByName,
		ub.Name as UpdatedByName,
		count(nt.Id) over() as Total
        FROM [Note] AS nt
		LEFT JOIN [User] AS cb On cb.Id = nt.CreatedBy
		LEFT JOIN [User] AS ub On ub.Id = nt.UpdatedBy
		WHERE 
		(@leadId = 0 OR @leadId = nt.LeadId)
		AND 
		(@customerId = 0 OR @customerId = nt.CustomerId)
	)
	
	SELECT *  From Records
	Order by Records.UpdatedOn DESC
	offset @offset rows  
	FETCH NEXT @limit rows only
END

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
		count(ld.Id) over() as Total,
		IIF(@statusIds = '', 0, ls.Id) AS StatusFilter
        FROM [Lead] AS ld
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status]
		LEFT JOIN Appointment AS a ON a.LeadId = ld.Id
		WHERE (a.StartDate >= @appointmentFrom OR @appointmentFrom IS NULL)
			AND (a.StartDate <= @appointmentTill OR @appointmentTill IS NULL)
		)
	
	SELECT *  From Records WHERE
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
		CASE WHEN @sortcolumn = 'companyfrom' AND @order = 1 THEN CompanyFrom END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO
ALTER TABLE [Lead]
	ADD Contact_Id int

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
		CONCAT(co.FirstName , ' ', co.LastName)as ContactName,
		co.Phone_Dialcode as ContactDialCode,
		co.MobilePhone as ContactMobile,
		us.Name as ResponsibleName,
		ls.Name as LeadStatus,
		ls.Color as StatusColor,
		lna.Id as NextAppointmentId,
		lna.Name as NextAppointmentName,
		lna.StartDate as NextAppointmentStartDate,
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
		LEFT JOIN [User] AS us On us.Id = ld.[Responsible]
		LEFT JOIN LeadStatus AS ls On ls.Id = ld.[Status]
		LEFT JOIN Contact AS co On co.Id = ld.Contact_Id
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
		CASE WHEN @sortcolumn = 'nextappointmentstartdate' AND @order = 1 THEN NextAppointmentStartDate END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO

CREATE TABLE [dbo].[LeadContact](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LeadId] int NOT NULL,
	[FirstName] [varchar](100),
	[LastName] [varchar](100),
	[Email] varchar(100),
	[MobilePhone] varchar(50),
	[Phone_Dialcode] varchar(50),
	[IsMain] bit NOT NULL,
	[IsActive] bit NOT NULL,
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int
 CONSTRAINT [PK_LeadContact] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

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
		CASE WHEN @sortcolumn = 'nextappointmentstartdate' AND @order = 1 THEN NextAppointmentStartDate END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END

GO
INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES ('Leads', 'Leads', 1, '/leads', 'leads', 'mdi-account-alert', 3, 0, 0, 0, 'Leads', 'Leads')
GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES ('Leads', 'Leads', 1, '/leads', 'leads', 'mdi-account-alert', 7, 1, 0, 0, 'Leads', 'Leads')
GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Leads', 'Leads', 1, '/leads_settings', 'leadsettings', 'mdi-account-alert', 63, 0, 0, 1, 'Leads', 'Leads')

GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Lead status', 'Lead status', 1, '/lead_status', 'leadstatus', 'mdi-list-status', 64, 0, (select Id from [WebPage] where ModuleId = 'leadsettings'), 1, 'Lead status', 'Lead status')

GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Lead outcome', 'Lead outcome', 1, '/lead_outcome', 'leadstatus', 'mdi-location-exit', 65, 0, (select Id from [WebPage] where ModuleId = 'leadsettings'), 1, 'Lead outcome', 'Lead outcome')

GO

ALTER TABLE [Offer]
	ADD LeadId int

GO

ALTER PROCEDURE [dbo].[P_PaginateOffers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @customerid int,  
    @typeId int,  
	@status varchar(MAX),
	@createdOnFrom datetime,
	@createdOnTill datetime
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
    SELECT  
        [Offer].Id,  
        [Offer].Number,  
        [Offer].Name,  
        [Offer].StartDate,  
        [Offer].EndDate,  
		Customer_Id,  
		LeadId,
		LD.Name as LeadName,
        CP.Name AS CustomerName,  
		Emp.Name AS ProjectLead_Name,
		[Offer].Description,  
        [Offer].Status,   
        [Offer].Type,   
        [Offer].ParentOrderId, 
		[Offer].ChildOrderId,
		OfferType.Name As Type_Name,
		ParentOrder.Number As Parent_OrderNumber,
		ChildOrder.Number As Child_OrderNumber,
		( Select TOP (1) Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OfferBuilding.Building_Id FROM OfferBuilding Where OfferBuilding.Offer_Id = [Offer].Id) FOR JSON AUTO
			) AS Buildings,
		(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Ex_Vat,
		(SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Incl_Vat,
		IIF(@status = '', 0, [Offer].Status) AS StatusFilter  
        FROM [Offer]  
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
		LEFT JOIN [dbo].[Lead] LD ON LD.Id = LeadId  
		LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
		LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
		LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
		LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
		WHERE 
		(@customerid = 0 OR @customerid = [Offer].Customer_Id) -- customer filter
		AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
		AND (@createdOnFrom IS NULL OR [Offer].Created_On >= @createdOnFrom)
		AND (@createdOnTill IS NULL OR [Offer].Created_On <= @createdOnTill)
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
		ProjectLead_Name,
		LeadId,
		LeadName,
        StartDate, 
		EndDate,
        Status,
		Buildings,
		Description, 
		ParentOrderId,
		ChildOrderId,
		Type_Name,
		Parent_OrderNumber,
		Child_OrderNumber,
		Total_Ex_Vat,
		Total_Incl_Vat,
		count(Id) over() as Total
    FROM Records  
    WHERE  
    (  
        Number LIKE '%'+@search+'%'  
        OR Name LIKE '%'+@search+'%'  
        OR CustomerName LIKE '%'+@search+'%'  
		OR LeadName LIKE '%'+@search+'%'  
        OR Type_Name LIKE '%'+@search+'%'  
        OR ProjectLead_Name LIKE '%'+@search+'%'  
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'  
        OR Status LIKE '%'+@search+'%'  
		OR Description LIKE '%'+@search+'%'  
    )  
	AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))   
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,  
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,  
    CASE WHEN @sortcolumn = 'OfferNameNumber' AND @order = 0 THEN Number END ASC,  
    CASE WHEN @sortcolumn = 'OfferNameNumber' AND @order = 1 THEN Number END DESC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,  
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,  
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC, 
	CASE WHEN @sortcolumn = 'enddate' AND @order = 0 THEN EndDate END ASC,  
    CASE WHEN @sortcolumn = 'enddate' AND @order = 1 THEN EndDate END DESC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN Status END ASC,  
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'type_name' AND @order = 0 THEN Type_Name END ASC,  
    CASE WHEN @sortcolumn = 'type_name' AND @order = 1 THEN Type_Name END DESC,
	CASE WHEN @sortcolumn = 'child_ordernumber' AND @order = 0 THEN Child_OrderNumber END ASC,  
    CASE WHEN @sortcolumn = 'child_ordernumber' AND @order = 1 THEN Child_OrderNumber END DESC,  
	CASE WHEN @sortcolumn = 'parent_ordernumber' AND @order = 0 THEN Parent_OrderNumber END ASC,  
    CASE WHEN @sortcolumn = 'parent_ordernumber' AND @order = 1 THEN Parent_OrderNumber END DESC,  
	CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 0 THEN Total_Ex_Vat END ASC,  
    CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 1 THEN Total_Ex_Vat END DESC,  
	CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 0 THEN Total_Incl_Vat END ASC,  
    CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 1 THEN Total_Incl_Vat END DESC,  
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,  
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC ,  
	CASE WHEN @sortcolumn = 'leadname' AND @order = 0 THEN LeadName END ASC,  
    CASE WHEN @sortcolumn = 'leadname' AND @order = 1 THEN LeadName END DESC 
    offset @offset rows  
    FETCH NEXT @limit rows only  

EXEC sp_recompile P_PaginateOffers

END

GO

INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES
('["organizationnumber","name","contactname","email","leadstatus","responsiblename","nextappointmentstartdate","actions"]', 'lead_list')

GO
