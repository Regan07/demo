Alter table SystemConfiguration
	Add
		Order_Service_Report_Pdf_Template_Id int;
GO

Update SystemConfiguration 
		Set Order_Service_Report_Pdf_Template_Id = 1;
GO