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
           ,'Internal Equipments'
           ,1
           ,'/internal_equipments'
           ,'hse_internal_equipments'
           ,null
           ,'mdi-dresser'
           ,0
           ,1
           ,0
           ,0
           ,'layout.internalEquipment');

Go



Update WebPage Set Order_No = (Select Order_No + 1 FROM WebPage WHERE Path = '/event_report' AND Is_Mobile_Page = 1) where (Path = '/internal_equipments' AND Is_Mobile_Page = 1);