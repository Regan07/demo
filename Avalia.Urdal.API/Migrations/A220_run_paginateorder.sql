INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0)
GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'latestbookingstatus') WHERE Module = 'order_filter_list'