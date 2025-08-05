Delete from CustomerChecklist;

Go

ALTER TABLE [dbo].[CustomerChecklist]
    ADD Customer_Id int;
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0);

Go