ALTER TABLE [Order]
	ADD 
		UnInvoicedRowsCount int;
GO;

Update [Order] Set UnInvoicedRowsCount = (SELECT COUNT(*) FROM  [OrderOverview] 
					WHERE 
						Order_Id = [Order].Id 
						AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
						AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
					);


GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0);