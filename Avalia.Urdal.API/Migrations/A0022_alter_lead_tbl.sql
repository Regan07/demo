
Alter table [Lead]
Add [SharePoint_Link] [varchar](2000) NULL,
	[SharePoint_Id] [varchar](200) NULL,
	AzureSharePath [varchar](2000) NULL;

GO 

Alter table SharePointSetting
Add
	Lead_Base_Folder_Id varchar(250);