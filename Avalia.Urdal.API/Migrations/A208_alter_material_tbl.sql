ALTER TABLE OrderOverview
	ADD IsFixedPriceRowForCredit bit;

GO

ALTER TABLE OrderProduct
	ADD IsFixedPriceRowForCredit bit;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0)
GO