alter table SystemConfiguration
Add
	TenantTemplate varchar(250)
Go

Update SystemConfiguration
	Set TenantTemplate = 'digitool'
Go