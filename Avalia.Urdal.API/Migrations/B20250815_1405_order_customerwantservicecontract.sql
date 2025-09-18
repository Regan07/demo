ALTER TABLE [Order]
	 Add CustomerWantServiceContract bit NULL, ServiceContractMonth int NULL

GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'customerwantservicecontract') WHERE Module = 'order_filter_list'

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('order', 'customerwantservicecontract', 'message.order.customerwantservicecontract', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'servicecontractid') + 1, 0, 0, 0, 'field');

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('order', 'servicecontractmonth', 'message.order.servicecontractmonth', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'customerwantservicecontract'), 0, 0, 0, 'field');

GO

INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateOrderPaginationView.sql' ,0);
-- INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0);
-- INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrdersForPWA.sql' ,0);
-- INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCount.sql' ,0);
-- INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCountForPWA.sql' ,0);