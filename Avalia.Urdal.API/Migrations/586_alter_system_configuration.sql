Alter table SystemConfiguration
Add
	DashboardOptions varchar(max)
Go

Update [SystemConfiguration] Set DashboardOptions = '["default"]'
Go