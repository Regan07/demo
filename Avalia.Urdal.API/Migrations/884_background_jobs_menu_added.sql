INSERT INTO [WebPage] (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
	VALUES('Background jobs', 'Background jobs','Background jobs', 'Background jobs', 1, '/background_jobs', 'background_jobs', 'mdi-motion-play-outline', 23, 0, 0, 0, 'layout.backgroundJobs' )
GO

DELETE FROM [WebPage] where Path = '/product_type'