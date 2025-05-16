ALTER TABLE [Order]
	ADD 
		UnInvoicedRowsCount int;
GO;

Update [Order] Set UnInvoicedRowsCount = (SELECT COUNT(*) FROM  [OrderOverview] 
					                                    WHERE 
						                                    Order_Id = [Order].Id
						                                    AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
			                                                AND ([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0)
			                                                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0)
			                                                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0)
			                                                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
			                                                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0)
					                                );


GO


UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'invoicedStateWithUninvoicedLines') WHERE Module = 'order_filter_list'



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0);



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCount.sql' ,0);




INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrdersForPWA.sql' ,0);



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCountForPWA.sql' ,0);