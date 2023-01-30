INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
                VALUES (N'Measures', N'Measures', 1, NULL, NULL, NULL, N'mdi-tape-measure', 51, 0, 0, 1)
GO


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
           ,'/measures_status'
           ,null
           ,null
           ,'mdi-list-status'
           ,51
           ,0
           ,0
           ,1
           ,'common.status');
Go

Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Name_NO = 'Measures' and Is_Setting_Page = 1) where Path = '/measures_status';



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
           ,'/event_status'
           ,null
           ,null
           ,'mdi-list-status'
           ,51
           ,0
           ,0
           ,1
           ,'common.status');
Go



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/event_notification') where Path = '/event_status';