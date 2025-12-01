INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, 
Order_No, Is_Mobile_Page, Is_Setting_Page, Parent_Id)
VALUES ('Work type', ' Work type', 'Work type', 'Work type', 
	1, '/inspection_work_types', 'mdi-package-variant-closed', 56, 0, 1,
		(Select WebPage.Id FROM WebPage WHERE Path = '/inspection'));