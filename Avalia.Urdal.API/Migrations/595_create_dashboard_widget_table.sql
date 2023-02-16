CREATE TABLE [dbo].[DashboardWidget](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ActionFor] varchar(100),
	[BackgroundColor] varchar(100),
	[Icon] varchar(100),
	[Module] varchar(100),
	[RoutePath] varchar(100),
	[IsEnabled] bit,
	[Title] varchar(100)
 CONSTRAINT [PK_DashboardWidget] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO