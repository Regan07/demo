Alter Table ProductHistory
	Add WayOfUpdate varchar(500);

GO


Update ProductHistory Set WayOfUpdate = 'by_import' Where [Type] = 'product_updated_from_excel_import' OR [Type] = 'product_created_from_excel_import';

Update ProductHistory Set WayOfUpdate = 'by_direct_update' Where [Type] = 'product_created' OR [Type] = 'product_updated';