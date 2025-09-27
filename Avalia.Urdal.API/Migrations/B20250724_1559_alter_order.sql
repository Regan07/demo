ALTER TABLE [Order] 
    ADD 
        RestCreatedFrom int;
Go

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderDetailView.sql' ,0);