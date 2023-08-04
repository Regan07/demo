ALTER TABLE HSEProcessDiagram
	Add SharePoint_Id varchar(100),
	SharePoint_Link varchar(1000),
	AzureSharePath varchar(2000)
Go

Alter table [SharePointSetting]
Add [HSEProcess_Base_Folder_Id] [varchar](100) NULL;
