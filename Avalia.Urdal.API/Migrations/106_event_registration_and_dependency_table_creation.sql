CREATE TABLE [dbo].[Event](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Type] [int] NULL,
	[Title] [varchar](200) NOT NULL,
	[ProjectId] [int] NULL,
	[Number] [varchar](100) NOT NULL,
	[LocationId] [int] NULL,
	[CategoryId] [int] NULL,
	[EstCost]  [float] NULL,
	[Deadline]  [datetime] NULL,
	[Severity] [int] NULL,
	[Status] [int] NULL,
	[Description] [varchar](max) NULL,
	[Date]  [datetime] NULL,
	[Actions] [varchar](max) NULL,
	[ReportedBy] [varchar](max) NOT NULL,
	[Reason] [varchar](max) NULL,
	[UnderlyingReason] [varchar](max) NULL,
	[CorrectiveActions] [varchar](max) NULL,
	[MeasureOfEffect] [varchar](max) NULL,
	[Responsible] [int] NOT NULL,
	[CopyTo] [varchar](max) NULL,
	[ReminderOn] [bit] NULL,
	[ReminderDate]  [datetime] NULL,
	[SharePoint_Link] [varchar](max) NULL,
	[SharePoint_Id] [varchar](max) NULL
 CONSTRAINT [PK_Event] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];


CREATE TABLE [dbo].[EventNotificationSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Responsible] [varchar](max) NULL,
	[CopyTo] [varchar](max) NULL,
	[SendReminderToResponsible] [bit] NOT NULL,
	[SendReminderToCopyToPersons] [bit] NOT NULL,
	[SendReminderToAuthor] [bit] NOT NULL,
	[SendReminderToAll] [bit] NOT NULL,
	[DaysBeforeSendReminder]  [int] NULL,
	[Status]  [int] NULL,
 CONSTRAINT [PK_EventNotification] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[EventCategory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[Is_Default] [bit] NOT NULL,
	[Position]  [int] NULL,
 CONSTRAINT [PK_EventCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[EventLocation](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[Is_Default] [bit] NOT NULL,
 CONSTRAINT [PK_EventLocation] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];


Alter table [SharePointSetting]
Add [Events_Base_Folder_Id] [varchar](max) NULL;