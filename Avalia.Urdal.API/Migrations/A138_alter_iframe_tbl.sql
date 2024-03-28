ALTER TABLE [IframeDashboard]
	Add ModuleId int;
GO

UPDATE [IframeDashboard] set ModuleId = 24;