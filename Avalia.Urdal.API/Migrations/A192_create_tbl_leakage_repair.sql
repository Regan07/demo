CREATE TABLE [dbo].[ChecklistLeakageOrRepair](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChecklistId] [int] NOT NULL,
	[ModuleId] [int] NOT NULL,
	[Data] varchar(max),
	[IsLeakage] bit NOT NULL,
	[IsRepair] bit NOT NULL,
	[CreatedOn] datetime NOT NULL,
	[CreatedBy] int NOT NULL,
	[UpdatedOn] datetime NOT NULL,
	[UpdatedBy] int NOT NULL,
 CONSTRAINT [PK_ChecklistLeakageOrRepair] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO