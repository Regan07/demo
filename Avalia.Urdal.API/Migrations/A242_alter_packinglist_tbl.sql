Alter table PackingList
	Add
		Number int;

Go

Update PackingList Set Number = Id;

Go

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);
GO