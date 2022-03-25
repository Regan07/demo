Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Offers_Base_Folder_Id'
          AND Object_ID = Object_ID(N'SharePointSetting'))
BEGIN
  
	Alter table [SharePointSetting]
Add
	Offers_Base_Folder_Id varchar(500)
END
Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Project_Base_Folder_Id'
          AND Object_ID = Object_ID(N'SharePointSetting'))
BEGIN
  
	Alter table [SharePointSetting]
Add
	 Project_Base_Folder_Id varchar(500)
END
Go 