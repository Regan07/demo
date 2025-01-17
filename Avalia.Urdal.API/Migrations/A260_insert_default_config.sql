Alter table SystemConfiguration
	Add
		Supplier_Order_Pdf_Template_File_Id int;
Go

Update SystemConfiguration 
		Set Supplier_Order_Pdf_Template_File_Id = 1;
Go