ALTER TABLE OfferPaginationView
    ALTER COLUMN DeliveryTerm nvarchar(max) NULL;



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateOfferPaginationView.sql' ,0);