CREATE TABLE [dbo].[ChecklistBackgroundJob](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChecklistId] [varchar](200),
	[FieldUniqueId] [varchar](200),
	[Action] [varchar](100),
	[HangfireJobId] varchar(250),
 CONSTRAINT [PK_ChecklistBackgroundJob] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO