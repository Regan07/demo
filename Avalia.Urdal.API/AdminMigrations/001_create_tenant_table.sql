CREATE TABLE [dbo].[Tenant](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerDomain] [varchar](255) NULL,
	[Name] [varchar](255) NULL,
	[Domain] [varchar](80) NULL,
	[DBName] [varchar](100) NULL,
	[ConnectionString] [varchar](1000) NULL,
	[IsActive] bit null,
	[ThemeColor] varchar(20) null,
	[Logo] varchar(250) null
 CONSTRAINT [PK_Tenant] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO