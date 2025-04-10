Alter Table [Order]
	Add Progress decimal(18, 2);

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('order', 'progress', 'message.common.progress', 15, 0, 0, 'field');
GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0);