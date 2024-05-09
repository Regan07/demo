Alter table SystemConfiguration
	Add
		Offer_Report_Pdf_Template_File_Id int;
Go

Update SystemConfiguration 
		Set Offer_Report_Pdf_Template_File_Id = 1;
Go