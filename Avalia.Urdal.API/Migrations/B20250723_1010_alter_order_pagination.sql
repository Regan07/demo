UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'enoughstockforpacking') WHERE Module = 'order_filter_list';

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderOverview_StockPacking_CTE_Performance')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_OrderOverview_StockPacking_CTE_Performance]
    ON [dbo].[OrderOverview] ([Order_Id], [Entry_Type], [Product_Id], [Invoice_Id], [IsPackedAndStockAdjusted])
    INCLUDE ([Qty], [Is_Excluded], [Is_Excluded_From_Invoice])
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, 
          DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Product_StockItem_Performance')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Product_StockItem_Performance]
    ON [dbo].[Product] ([Id], [StockItem])
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, 
          DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WarehouseReceivedOrder_CTE_Performance')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_WarehouseReceivedOrder_CTE_Performance]
    ON [dbo].[WarehouseReceivedOrder] ([ProductId])
    INCLUDE ([ReceivedQty], [AdjustedQty])
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, 
          DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Order_Status_Id_Performance')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Order_Status_Id_Performance]
    ON [dbo].[Order] ([Id], [Status])
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, 
          DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderStatusList_Status_IsClosed_Performance')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_OrderStatusList_Status_IsClosed_Performance]
    ON [dbo].[OrderStatusList] ([Status], [IsClosed])
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, 
          DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
END

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrdersForPWA.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCount.sql' ,0);

