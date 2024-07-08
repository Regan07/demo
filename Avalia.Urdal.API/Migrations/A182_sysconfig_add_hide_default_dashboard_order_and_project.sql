Alter table SystemConfiguration
Add
	ShowOrderDefaultDashboard bit;
GO

Update SystemConfiguration 
		Set ShowOrderDefaultDashboard = 1;
GO

Alter table SystemConfiguration
Add
	ShowProjectDefaultDashboard bit;
GO

Update SystemConfiguration 
		Set ShowProjectDefaultDashboard = 1;
GO