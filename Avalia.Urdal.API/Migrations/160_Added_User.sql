/*Go
ALTER TABLE [User]
ADD SharePoint_Id varchar(100) null,SharePoint_Link varchar(1000) null
Go
 
ALTER TABLE [SharePointSetting]
ADD Employee_Base_Folder_Id varchar(100) null
Go
 
ALTER TABLE [CommonSetting]
ADD Company_Day_Start_Time varchar(50) null,Company_Day_End_Time varchar(50) null
Go

Go
ALTER TABLE [Project]
ADD Tripletex_Id  varchar(100) null,Tripletex_Url varchar(1000) null
*/
GO
ALTER TABLE Project DROP CONSTRAINT UQ__Project__78A1A19D13E08042;
ALTER TABLE Project
ALTER COLUMN  Number int not null;
-- sets up a new default constraint with easy to remember name
ALTER TABLE Project
ADD UNIQUE ([Number]);
Go
