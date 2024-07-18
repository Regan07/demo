
UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'hasnodefaultchecklist') WHERE Module = 'equipment_filter_list'

GO



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0)
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0)
GO
