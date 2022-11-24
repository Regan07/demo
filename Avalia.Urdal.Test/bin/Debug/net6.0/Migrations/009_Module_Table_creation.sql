CREATE TABLE[dbo].[Modules](
	[Id][int] IDENTITY(1, 1) NOT NULL,
	[Name] [varchar] (100) NULL,
	[Type] [int] NOT NULL,
	[IsEnabled] [bit] NOT NULL,
	[Path] [varchar](max) NULL,
	[Url] [varchar](max) NULL,
	[Icon] varchar(100) NULL,
    [ModuleId] varchar(100) NULL,
 CONSTRAINT[PK_Modules] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY]
) ON[PRIMARY]