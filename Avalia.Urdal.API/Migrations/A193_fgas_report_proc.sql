INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetFGasReport.sql' ,0);
IF NOT EXISTS (select [Path] from [dbo].[WebPage] where [Path] = '/f_gas_reports')
BEGIN
INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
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
           ('F-gas Reports'
           ,'F-gas Reports'
           ,'F-gas Reports'
           ,'F-gas Reports'
           ,1
           ,'/f_gas_reports'
           ,null
           ,null
           ,'mdi-gas-cylinder'
           ,22
           ,0
           ,16
           ,0);
End

Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/f_gas_reports'