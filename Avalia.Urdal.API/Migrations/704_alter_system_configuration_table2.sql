IF COL_LENGTH ('[SystemConfiguration]', 'Order_Confirmation_Pdf_Template_File_Id') IS NULL
BEGIN
	Alter table SystemConfiguration
	Add
		Order_Confirmation_Pdf_Template_File_Id int;
END
Go


Update SystemConfiguration 
		Set Order_Confirmation_Pdf_Template_File_Id = 1;