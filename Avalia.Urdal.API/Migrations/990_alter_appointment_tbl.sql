CREATE TABLE [dbo].[AppointmentOccurrence](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AppointmentId] int NOT NULL,
	[OutlookEventId] varchar(250),
	[StartDate] datetime NULL,
	[EndDate] datetime NULL,
	[IsCompleted] bit NOT NULL,
	[CreatedOn] datetime NOT NULL,
	[CreatedBy] int NOT NULL,
	[UpdatedOn] datetime NOT NULL,
	[UpdatedBy] int NOT NULL
 CONSTRAINT [PK_AppointmentOccurrence] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO