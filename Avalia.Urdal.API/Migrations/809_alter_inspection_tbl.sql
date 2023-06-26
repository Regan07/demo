Alter table Inspection
Add [SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL,
	AzureSharePath varchar(2000)

Go

Alter table InspectionChecklist
	ALTER COLUMN Status int null
Go