INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'totalCustomers', N'#005191', N'mdi-contacts', N'customers_widget', N'/customers', 1, N'message.layout.customers')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'totalOrders', N'#85a312', N'mdi-cart', N'projects_widget', N'/orders', 1, N'message.common.Orders')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'totalHours', N'#578cb6', N'mdi-clock-check', N'hours_widget', N'/timer/approval_hours', 1, N'message.order.hours')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'totalAbsenceHours', N'#85a312', N'mdi-update', N'absencehours_widget', NULL, 1, N'message.common.absenceHours')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'thisMonthSale', N'#005191', N'mdi-store', N'monthly_sale_widget', NULL, 1, N'message.common.saleThisMonth')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'thisYearSale', N'#85a312', N'mdi-credit-card-outline', N'yearly_sale_widget', NULL, 1, N'message.common.totalThisYear')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'offerSumInThisMonth', N'#578cb6', N'mdi-desktop-mac', N'offer_widget', NULL, 1, N'message.common.offerValuesThisMonth')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'acceptedOfferSumInThisMonth', N'#85a312', N'mdi-desktop-mac', N'offer_widget', NULL, 1, N'message.common.acceptedOfferValueThisMonth')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'totalDeviationInThisYear', N'#578cb6', N'mdi-desktop-mac', NULL, NULL, 0, N'message.dashboardWidget.totalDeviationInThisYear')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'offerSumInThisYear', N'#578cb6', N'mdi-desktop-mac', NULL, NULL, 0, N'message.dashboardWidget.offerSumInThisYear')
GO
INSERT [dbo].[DashboardWidget] ([ActionFor], [BackgroundColor], [Icon], [Module], [RoutePath], [IsEnabled], [Title]) VALUES (N'acceptedOfferSumInThisYear', N'#578cb6', N'mdi-desktop-mac', NULL, NULL, 0, N'message.dashboardWidget.acceptedOfferSumInThisYear')
GO