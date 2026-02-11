ALTER TABLE OrderPaginationView
	ADD DeliveryTerms_Id int NULL;

GO

ALTER TABLE OfferPaginationView
	ADD DeliveryTerms_Id int NULL;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0)
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOffers.sql' ,0)
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateOrderPaginationView.sql' ,0)
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateOfferPaginationView.sql' ,0)
GO

UPDATE [OrderPaginationView]
SET DeliveryTerms_Id = (
    SELECT DeliveryTerms_Id
    FROM [Order]
    WHERE [Order].Id = [OrderPaginationView].OrderId
);

GO

UPDATE [OfferPaginationView]
SET DeliveryTerms_Id = (
    SELECT DeliveryTerms_Id
    FROM [Offer]
    WHERE [Offer].Id = [OfferPaginationView].OfferId
);