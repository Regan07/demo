INSERT INTO [DashboardChart]
	(ChartName, Title, SortOrder, IsEnabled, Module)
	VALUES ('lead_calls_chart', 'message.dashboard.leadCallsChart', (Select Count(*) + 1  as SortOrder from DashboardChart), 0, 'dashboard');

GO