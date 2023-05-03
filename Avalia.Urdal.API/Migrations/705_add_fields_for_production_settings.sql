Alter table SystemConfiguration
Add
HasProductionModule bit,
ProductionType int,
HasAkontoCalculation bit,
HasSimplifiedCustomerForm bit;

GO

CREATE TABLE [dbo].[WorkflowState](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[ShortName] [varchar](10) NULL,
	[IsActive] [bit] NULL,
	[Description] [varchar](max) NULL,
	[Checklist_Template_Ids] [varchar](max) NULL,
 CONSTRAINT [PK_WorkflowState] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

INSERT INTO [dbo].[WorkflowState]
           ([Name]
           ,[ShortName]
           ,[IsActive])
     VALUES
           ('Planning' ,'' ,1),
		   ('Stamp out' ,'' ,1),
		   ('Packing' ,'' ,1)
GO

CREATE TABLE [dbo].[ProductWorkFlow](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[IsActive] [bit] NULL,
	[Position] [int] NULL,
	[IsDefault] [bit] NULL,
	[States] [varchar](255) NULL,
	[Is_Generate_WIN] [bit] NULL,
 CONSTRAINT [PK_ProductWorkFlow] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[WorkOrderColumn](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[Order] int NULL,
	[IsActive] [bit] NULL
 CONSTRAINT [PK_WorkOrderColumn] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[CalendarMeetingType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[ShortName] [varchar](50) NULL,
	[Order] int NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_CalendarMeetingType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[CalendarMeetingState](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[ShortName] [varchar](50) NULL,
	[Order] int NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_CalendarMeetingState] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO