INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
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
           ('Internal Equipments'
           ,'Internt Utstyr'
           ,1
           ,'/internal-equipments'
           ,null
           ,null
           ,'mdi-dresser'
           ,21
           ,0
           ,16
           ,0
           ,'equipment.internalEquipments');

Go



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/expertise' AND Parent_Id > 0) where Path = '/internal-equipments';