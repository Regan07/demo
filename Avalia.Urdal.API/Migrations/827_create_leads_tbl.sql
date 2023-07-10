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
	[IsActive] bit NOT NULL,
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
	[Title] [varchar](255) NOT NULL,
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