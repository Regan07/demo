ALTER TABLE WarehouseOrder
	ADD SaleOrderIds varchar(MAX);

GO

ALTER TABLE WarehouseOrderItem
	ADD IsCreatedFromBackOrder bit;

GO

ALTER TABLE OrderOverview
	ADD IsSupplierOrderCreatedByBackOrder bit,
		HasNotificationSentForPicking bit;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverviewsForStockListPage.sql' ,0)
GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0)
GO