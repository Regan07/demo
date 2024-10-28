ALTER TABLE [ProductSupplier]
	ADD Active bit;

GO

UPDATE [ProductSupplier] SET Active = 1;

GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetSupplierProductAndPackages.sql' ,0);

GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_SearchForProductBySupplier.sql' ,0);
