Update WebPage Set Name_NO = 'Tilbud' where Path = '/offers'
Update WebPage Set Order_No = 5 where Path = '/offers'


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
           ,[Is_Setting_Page])
     VALUES
           ('Resource planner'
           ,'Ressursplanlegger'
           ,1
           ,'/resourceplanner'
           ,null
           ,null
           ,'mdi-calendar-range'
           ,3
           ,0
           ,0
           ,0)