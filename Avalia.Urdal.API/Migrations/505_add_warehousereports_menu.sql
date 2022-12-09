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
           ('Warehouse reports'
           ,'Warehouse reports'
           ,1
           ,'/warehouse_reports'
           ,null
           ,null
           ,'mdi-archive'
           ,21
           ,0
           ,0
           ,0
           ,'layout.warehouseReports');



Update WebPage Set
    Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports'),
    Order_No = (Select WebPage.Order_No FROM WebPage WHERE Path = '/standardreports')
where Path = '/warehouse_reports'