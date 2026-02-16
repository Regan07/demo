ALTER TABLE Event
	ADD CustomerId int NULL;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEvents.sql' ,0)
GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEventPaginationTotalCount.sql' ,0)
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('customer', 'tab_deviations', 'message.layout.deviation', 20, 1, 0, 0, 'tab');
GO