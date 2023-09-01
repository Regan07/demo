CREATE TABLE [dbo].[CommonBackgroundJob](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ModuleId] int NOT NULL,
	[Description] varchar(MAX) NULL,
	[Status] int NULL,
	[IsSeen] [bit] NOT NULL,
	[CreatedOn] datetime NOT NULL,
	[CreatedBy] int NOT NULL,
	[CompletedOn] datetime NULL,
	[CompletedBy] int NULL,

 CONSTRAINT [PK_CommonBackgroundJob] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO