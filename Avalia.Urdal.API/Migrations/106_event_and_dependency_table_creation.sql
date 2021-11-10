CREATE TABLE [dbo].[Event](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Type] [int] NULL,
	[Title] [varchar](200) NOT NULL,
	[ProjectId] [int] NULL,
	[Sort_Order] [int](100) NULL,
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
	[ReportedBy] [varchar](max) NULL,
	[Reason] [varchar](max) NULL,
	[UnderlyingReason] [varchar](max) NULL,
	[CorrectiveActions] [varchar](max) NULL,
	[MeasureOfEffect] [varchar](max) NULL,
	[Responsible] [int] NULL,
	[CopyTo] [varchar](max) NULL,
	[ReminderOn] [bit] NULL,
	[ReminderDate]  [datetime] NULL,
	[ModifiedAt]  [datetime] NULL,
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
	[SendReminderToResponsible] [bit] NULL,
	[SendReminderToCopyToPersons] [bit] NULL,
	[SendReminderToAuthor] [bit] NULL,
	[SendReminderToAll] [bit] NULL,
	[DaysBeforeSendReminder]  [int] NULL,
	[Status]  [int] NULL,
 CONSTRAINT [PK_EventNotification] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[EventCategory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NOT NULL,
	[IsActive] [bit] NULL,
	[Is_Default] [bit] NULL,
	[Position]  [int] NULL,
 CONSTRAINT [PK_EventCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[EventLocation](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NOT NULL,
	[IsActive] [bit] NULL,
	[Is_Default] [bit] NULL,
 CONSTRAINT [PK_EventLocation] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];


Alter table [SharePointSetting]
Add [Events_Base_Folder_Id] [varchar](max) NULL;