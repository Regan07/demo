UPDATE [SystemCustomization] set Value = 
	JSON_MODIFY([Value], 'append $', JSON_QUERY(N'{"key":"orderLinesToInvoice","isactive":true,"order":11}')) 
	WHERE [Key] = 'orderdashboard_chartbars';
GO

ALTER TABLE [DashboardChart]
 ADD Module varchar(255);

GO

UPDATE [DashboardChart] set Module = 'dashboard'

GO

INSERT INTO [DashboardChart]
	(ChartName, Title, SortOrder, IsEnabled, Module)
	VALUES ('cost_earning_chart', 'message.common.CostvsEarning', 8, 1, 'project');

GO
ALTER TABLE [Project]
 ADD  [Participant_Status] varchar(MAX),
	  [Participant] varchar(MAX);