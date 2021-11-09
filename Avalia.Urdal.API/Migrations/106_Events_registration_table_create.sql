CREATE TABLE [dbo].[Event](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Type] [int] NULL,
	[Title] [varchar](200) NOT NULL,
	[ProjectId] [int] NULL,
	[Number] [varchar](100) NOT NULL,
	[Location] [varchar](600) NULL,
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
	[ReminderDate]  [datetime] NULL
 CONSTRAINT [PK_Event] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[EventAttachment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EventId] [int] NOT NULL,
	[FileOriginalName] [varchar](600) NULL,
	[FileGuid] [varchar](400) NOT NULL,
 CONSTRAINT [PK_EventAttachment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];