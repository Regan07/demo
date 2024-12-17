
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);

GO

ALTER TABLE PackingListItem
    ADD ShopifyFulfillmentOrderLineItemId bigint;