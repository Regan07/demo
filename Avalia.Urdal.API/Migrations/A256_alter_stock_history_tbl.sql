ALTER TABLE [ProductStockHistory]
	ADD [ReceivedDate] datetime;

GO

UPDATE [ProductStockHistory] SET [ReceivedDate] = [Date];

GO

ALTER TABLE [WarehouseOrderItem]
	ADD [ReceivedOn] datetime;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateProductBatchHistories.sql' ,0)
GO