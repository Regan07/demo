Alter table OrderOverview
Add
	StockNotAdjustedDuringCredit bit;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0)
GO

