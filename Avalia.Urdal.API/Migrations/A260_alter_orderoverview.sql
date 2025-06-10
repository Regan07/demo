ALTER TABLE [OrderOverview]
 ADD NotifiedUserForPicking bit;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0)
GO