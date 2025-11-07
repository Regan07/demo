ALTER TABLE [OrderStatusList]
    ADD Release_Reserved_Stock BIT NOT NULL DEFAULT 0;
GO

UPDATE [OrderStatusList] SET Release_Reserved_Stock = 1 WHERE IsClosed = 1;
GO

INSERT INTO [dbo].[ProcedureMigrations]
    ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverviewsForStockListPage.sql' ,0);