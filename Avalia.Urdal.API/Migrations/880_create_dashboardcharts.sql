CREATE TABLE [dbo].[DashboardChart](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChartName] varchar(100),
	[Title] varchar(255),
	[SortOrder] int NOT NULL,
	[IsEnabled] bit NOT NULL
 CONSTRAINT [PK_DashboardChart] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

SET IDENTITY_INSERT [dbo].[DashboardChart] ON 
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (1, N'projects_chart', N'message.layout.orders', 1, 1)
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (2, N'turnover_chart', N'message.dashboard.turnOverMonth', 2, 1)
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (3, N'projects_budget', N'message.dashboardWidget.projectsBudget', 5, 1)
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (4, N'cost_earning_chart', N'message.common.CostvsEarning', 6, 1)
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (5, N'resource_calendar_chart', N'message.dashboard.resourceCalendar', 7, 1)
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (15, N'sale_performance_chart', N'message.common.SalePerformance', 3, 1)
GO
INSERT [dbo].[DashboardChart] ([Id], [ChartName], [Title], [SortOrder], [IsEnabled]) VALUES (16, N'top_categories_chart', N'message.common.TopCategories', 4, 1)
GO
SET IDENTITY_INSERT [dbo].[DashboardChart] OFF
GO