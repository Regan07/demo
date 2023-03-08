INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
                VALUES (N'Offer', N'Tilbud', 1, NULL, NULL, NULL, N'mdi-tag-multiple', 41, 0, 0, 1)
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
           ('Offer type'
           ,'Tilbud type'
           ,1
           ,'/offer_types'
           ,null
           ,null
           ,'mdi-format-list-bulleted-type'
           ,51
           ,0
           ,0
           ,1
           ,'common.type');
Go

Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Name_NO = 'Tilbud' and Is_Setting_Page = 1 and Order_No = 41) where Path = '/offer_types';