Alter table SystemConfiguration
Add
	IsSupplierSyncFromExternal bit NOT NULL DEFAULT(0);

GO

UPDATE SystemConfiguration set IsSupplierSyncFromExternal = 0;

GO