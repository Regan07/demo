Delete from WebPage where Path = '/scan_receipts';

GO

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('Expenses', 'Expenses', 1, '/expenses', 'mdi-wallet-plus-outline', 21, 1, 0,0);