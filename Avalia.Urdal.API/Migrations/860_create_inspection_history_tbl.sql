CREATE TABLE [dbo].[InspectionHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Inspection_Id] int NOT NULL,
	[FileName] varchar(max) NULL,
	[Type] varchar(25) NULL,
	[SharePointId] varchar(255) NULL,
	[AzurePath] varchar(2000) NULL,
	[CreatedBy] int NULL,
	[CreatedAt] datetime NULL,
	[Subject] varchar(255) NOT NULL,
	[Receipients] varchar(max) NULL,
 CONSTRAINT [PK_InspectionHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO