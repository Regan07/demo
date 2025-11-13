UPDATE [dbo].[Webpage]
SET [Name_EN] = N'Supplier invoices',
	[Name_NO] = N'Innkjøpsfakturaer',
	[Name_SW] = N'Supplier invoices',
	[Name_PO] = N'Supplier invoices'
WHERE [Path] = '/supplier_invoice'

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateSupplierInvoice.sql' ,0);
