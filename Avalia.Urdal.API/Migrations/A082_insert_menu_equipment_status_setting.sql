INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, Order_No,Is_Setting_Page, TranslationKey)
		VALUES ('Equipment status', 'Equipment status', 'Equipment status', 'Equipment status', 1, '/equipment_own_status', 'mdi-format-list-bulleted-type',
		(Select (WebPage.Order_No + 1) FROM WebPage WHERE Path = '/equipmenttypes'), 1, N'settings.equipmentStatus');
GO

Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/equipmenttypes') where Path = '/equipment_own_status'
Go