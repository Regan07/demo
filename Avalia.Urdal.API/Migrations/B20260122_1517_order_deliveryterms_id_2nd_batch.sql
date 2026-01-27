ALTER TABLE OrderPaginationView
	ADD DeliveryTerms_Name VARCHAR(MAX) NULL;

GO

ALTER TABLE OfferPaginationView
	ADD DeliveryTerms_Name VARCHAR(MAX) NULL;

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
SET 
    DeliveryTerms_Id = o.DeliveryTerms_Id,
    DeliveryTerms_Name = dt.Name
FROM [OrderPaginationView] opv
INNER JOIN [Order] o ON o.Id = opv.OrderId
LEFT JOIN [DeliveryTerm] dt ON dt.Id = o.DeliveryTerms_Id;

GO

UPDATE [OfferPaginationView]
SET 
    DeliveryTerms_Id = o.DeliveryTerms_Id,
    DeliveryTerms_Name = dt.Name
FROM [OfferPaginationView] opv
INNER JOIN [Offer] o ON o.Id = opv.OfferId
LEFT JOIN [DeliveryTerm] dt ON dt.Id = o.DeliveryTerms_Id;
