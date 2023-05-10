alter table SystemConfiguration
Add
	DefaultCurrency varchar(10)
Go


alter table [User]
Add
	IsSystemUser bit
Go