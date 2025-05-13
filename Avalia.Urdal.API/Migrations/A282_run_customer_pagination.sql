INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateCustomers.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetCustomerPaginationTotalCount.sql' ,0);
GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'zipfromto') WHERE Module = 'crm_filter_list'

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'lastnoteaddedfromtomenu') WHERE Module = 'crm_filter_list'