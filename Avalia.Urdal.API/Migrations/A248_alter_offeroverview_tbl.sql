Alter table OfferOrderOverview
	Add
		SaleAccountId int;
Go

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOfferOfferOrderOverview.sql' ,0);