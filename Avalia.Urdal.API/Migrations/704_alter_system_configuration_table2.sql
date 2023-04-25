IF COL_LENGTH ('[SystemConfiguration]', 'Order_Confirmation_Pdf_Template_File_Id') IS NULL
BEGIN
	Alter table SystemConfiguration
	Add
		Order_Confirmation_Pdf_Template_File_Id int;
END
Go


IF COL_LENGTH ('[SystemConfiguration]', 'Order_Confirmation_Pdf_Template_File_Id') IS NULL
BEGIN
	Update SystemConfiguration 
		Set Order_Confirmation_Pdf_Template_File_Id = 1;
	
END
Go