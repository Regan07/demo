INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
		VALUES ('Cost Accounts', 'Kostnadskonto', 1, '/costaccounts', 'mdi-sale-outline', 45, 0, (select Id from WebPage where Name_EN = 'Finance' and Is_Setting_Page = 1 and Path is null), 1, 'product.costAccount', 'Cost Accounts', 'Cost Accounts');