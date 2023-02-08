CREATE TABLE [dbo].[BackgroundJob](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CreatedBy] int,
	[CreatedAt] [datetime],
	[StartedAt] [datetime],
	[CompletedAt] [datetime],
	[Status] [varchar](200),
	[Action] [varchar](200),
	[Model] [varchar](max)
 CONSTRAINT [PK_BackgroundJob] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO