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
           ('Measures'
           ,'Measures'
           ,1
           ,'/deviationmeasures'
           ,null
           ,null
           ,'mdi-tape-measure'
           ,21
           ,0
           ,16
           ,0
           ,'layout.measure');

Go



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/expertise' AND Parent_Id > 0) where Path = '/deviationmeasures';