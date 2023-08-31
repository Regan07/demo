ALTER TABLE [SharePointSetting]
	ADD CustomerFolderProperty varchar(50);

GO

Update [SharePointSetting] set [CustomerFolderProperty] = 'name'

GO

ALTER TABLE [AzureStorageSetting]
	ADD CustomerFolderProperty varchar(50);

GO

Update [AzureStorageSetting] set [CustomerFolderProperty] = 'name'

GO