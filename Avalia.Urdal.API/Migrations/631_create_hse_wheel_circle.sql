CREATE TABLE [dbo].[HSEWheel](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](200),
	[Description] [varchar] (max),
	[HasFirstReminder] bit,
	[HasPastDueDateReminder] bit,
	[IsActive] bit,
	[FirstReminderRecepients] [varchar](max),
	[PastDueDateReminderRecepients] [varchar](max)
 CONSTRAINT [PK_HSEWheel] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[HSECircle](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HSEWheelId] int NOT NULL,
	[Name] [varchar](200),
	[Description] [varchar] (max),
	[DueDate] [datetime],
	[IsActive] bit
 CONSTRAINT [PK_HSECircle] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO