Alter table OrderStatusList
Add
	RestrictEditing bit;

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderDetailView.sql' ,0);