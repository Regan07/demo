CREATE TABLE [dbo].[OutlookEventReference](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ModuleId] int NOT NULL,
	[RecordId] int NOT NULL,
	[OutlookEventId] varchar(255) NOT NULL,
	[Organizer] varchar(200),
	[Attendees] varchar(2000),
	[MeetingUrl] varchar(2000)
 CONSTRAINT [PK_OutlookEventReference] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO