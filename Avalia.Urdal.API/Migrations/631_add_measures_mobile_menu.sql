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
           ,'hse_deviation_measures'
           ,null
           ,'mdi-tape-measure'
           ,0
           ,1
           ,0
           ,0
           ,'layout.measure');

Go



Update WebPage Set Order_No = (Select Order_No + 1 FROM WebPage WHERE Path = '/event_report' AND Is_Mobile_Page = 1) where (Path = '/deviationmeasures' AND Is_Mobile_Page = 1);