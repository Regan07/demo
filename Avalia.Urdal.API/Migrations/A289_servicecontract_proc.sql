INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateServiceContracts.sql' ,0)
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetServiceContractPaginationTotalCount.sql' ,0)
GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'createdon') WHERE Module = 'servicecontract_list'