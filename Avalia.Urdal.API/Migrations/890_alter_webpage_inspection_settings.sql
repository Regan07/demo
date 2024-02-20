INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
	VALUES('Inspection Settings', 'Inspection Settings', 1, '/inspection_settings', 'inspectionsettings', ' mdi-package-variant-closed-check', 64, 0, 
	(select Top(1) Parent_Id from [WebPage] where Path = '/refrigerants'), 1, 'settings.inspectionSettings', 'Inspection Settings', 'Inspection Settings')

GO
