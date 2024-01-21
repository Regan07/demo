Alter table SystemConfiguration
Add
	HideProductionOrderTabs bit NOT NULL DEFAULT(0);

GO

UPDATE SystemConfiguration set HideProductionOrderTabs = 0;

GO