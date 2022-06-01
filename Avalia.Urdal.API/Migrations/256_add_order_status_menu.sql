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
           ('Order Status Notification'
           ,'Ordre status varsel'
           ,1
           ,'/order_status'
           ,null
           ,null
           ,'mdi-order-bool-descending-variant'
           ,24
           ,0
           ,0
           ,1
           ,'layout.orderStatusNotification');