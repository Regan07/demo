-- =============================================
-- Create recommended index for performance optimization
-- =============================================
-- Check if index doesn't exist before creating
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID('WarehouseOrderItem') AND name = 'IX_WarehouseOrderItem_ProductNumber_OrderId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_WarehouseOrderItem_ProductNumber_OrderId
    ON [dbo].[WarehouseOrderItem](ProductNumber, OrderId)
    INCLUDE (Id)
    WITH (ONLINE = OFF, SORT_IN_TEMPDB = ON);
    PRINT 'Index IX_WarehouseOrderItem_ProductNumber_OrderId created successfully for ProductNumber search optimization.';
END
ELSE
BEGIN
    PRINT 'Index IX_WarehouseOrderItem_ProductNumber_OrderId already exists.';
END;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetWarehouseOrdersPaginationTotalCount.sql' ,0);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateWarehouseOrders.sql' ,0);
