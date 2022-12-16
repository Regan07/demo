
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
           ('Detail'
           ,'Detail'
           ,1
           ,'/equipmentdetail'
           ,null
           ,null
           ,'mdi-details'
           ,37
           ,0
           ,0
           ,1
           ,'settings.risks');
Go

Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE path = '/equipmentmodel') where Path = '/equipmentdetail';