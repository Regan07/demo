Alter table SystemConfiguration
	Add
		Order_Rental_Confirmation_Pdf_Template_Id int;
GO

Update SystemConfiguration 
		Set Order_Rental_Confirmation_Pdf_Template_Id = 1;
GO
