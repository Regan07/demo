IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'SharePoint_Id'
          AND Object_ID = Object_ID(N'User'))
BEGIN
 ALTER TABLE [User]
ADD SharePoint_Id varchar(100) null,SharePoint_Link varchar(1000) null
END
Go

 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Employee_Base_Folder_Id'
          AND Object_ID = Object_ID(N'SharePointSetting'))
BEGIN
    ALTER TABLE [SharePointSetting]
    ADD Employee_Base_Folder_Id varchar(100) null
END
Go
 
 
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Company_Day_Start_Time'
          AND Object_ID = Object_ID(N'CommonSetting'))
BEGIN
   ALTER TABLE [CommonSetting]
ADD Company_Day_Start_Time varchar(50) null,Company_Day_End_Time varchar(50) null
END
Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'Project'))
BEGIN
  
ALTER TABLE [Project]
ADD Tripletex_Id  varchar(100) null,Tripletex_Url varchar(1000) null
END
Go 

