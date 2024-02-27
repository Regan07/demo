ALTER TABLE [Order]
	DROP COLUMN Images_Folder_SharePoint_Id;

GO

ALTER TABLE [Order]
	DROP COLUMN Images_Folder_SharePoint_Link;
GO

ALTER TABLE [Order]
	DROP COLUMN Ask_Customer_During_Invoice;

GO

ALTER TABLE [Order]
	DROP COLUMN HourSalePrice;
GO

ALTER TABLE [Order]
	DROP COLUMN HourCostPrice;
GO

ALTER TABLE [User]
	DROP COLUMN DepartmentId;
GO