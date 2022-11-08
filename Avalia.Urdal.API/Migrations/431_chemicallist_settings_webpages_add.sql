INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (N'Chemical List', N'Stoffkartotek', 1, NULL, NULL, NULL, N'mdi-chemical-weapon', 50, 0, 0, 1)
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
           ('Categories'
           ,'Kategorier'
           ,1
           ,'/chemical_list_categories'
           ,null
           ,null
           ,'mdi-book-cog'
           ,51
           ,0
           ,0
           ,1
           ,'settings.risks');
Go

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
           ('Danger'
           ,'Farepiktogram'
           ,1
           ,'/chemical_list_dangers'
           ,null
           ,null
           ,'mdi-information-outline'
           ,52
           ,0
           ,0
           ,1
           ,'settings.danger');
Go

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
           ('Risks'
           ,'Risiko'
           ,1
           ,'/chemical_list_risks'
           ,null
           ,null
           ,'mdi-speedometer-slow'
           ,53
           ,0
           ,0
           ,1
           ,'settings.risks');
Go



Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Name_NO = 'Stoffkartotek' and Is_Setting_Page = 1) where Path = '/chemical_list_categories';
Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Name_NO = 'Stoffkartotek' and Is_Setting_Page = 1) where Path = '/chemical_list_dangers';
Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Name_NO = 'Stoffkartotek' and Is_Setting_Page = 1) where Path = '/chemical_list_risks';