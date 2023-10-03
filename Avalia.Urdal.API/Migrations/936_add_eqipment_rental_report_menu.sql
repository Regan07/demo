INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
           ,[IsEnabled]
           ,[Path]
           ,[ModuleId]
           ,[Url]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page]
           ,[TranslationKey])
     VALUES
           ('Equipment economy report'
           ,'Utleierapport'
           ,'Equipment economy report'
           ,'Equipment economy report'
           ,1
           ,'/equipment_economy'
           ,null
           ,null
           ,'mdi-chart-histogram'
           ,21
           ,0
           ,16
           ,0
           ,'layout.equipmentEconomyReports');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/equipment_economy'