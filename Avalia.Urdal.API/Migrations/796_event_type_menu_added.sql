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
           ('Status'
           ,'Status'
           ,1
           ,'/event_types'
           ,null
           ,null
           ,'mdi-alpha-t-box'
           ,51
           ,0
           ,0
           ,1
           ,'common.type');
Go



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/event_notification') where Path = '/event_types';