ALTER TABLE [ProductWorkFlow]
	ADD StartNumber int;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetPackageWinNumbersFromProduct.sql' ,0)
GO