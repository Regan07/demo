Alter table [SharePointSetting]
Add [Todo_Base_Folder_Id] [varchar](max) NULL;


Alter table [ToDo]
Add [SharePoint_Link] [varchar](max) NULL,
	[SharePoint_Id] [varchar](max) NULL;