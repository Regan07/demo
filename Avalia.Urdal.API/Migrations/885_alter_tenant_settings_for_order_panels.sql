ALTER TABLE [SystemConfiguration]
	ADD OrderPagePanels varchar(MAX);

GO

UPDATE [SystemConfiguration] set OrderPagePanels = '["advanced_resource_calendar", "budget_and_notifications", "pricing_options", "balances", "terms", "history"]'