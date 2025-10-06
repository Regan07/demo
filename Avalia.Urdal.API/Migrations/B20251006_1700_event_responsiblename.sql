INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEvents.sql' ,0);

GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'responsiblename') WHERE Module = 'events_list'