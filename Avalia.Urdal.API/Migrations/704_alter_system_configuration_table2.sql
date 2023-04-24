Alter table SystemConfiguration
Add
	Order_Confirmation_Pdf_Template_File_Id int;
Go

Update SystemConfiguration 
	Set Order_Confirmation_Pdf_Template_File_Id = 1;
Go