IF NOT EXISTS (SELECT * FROM sys.columns WHERE NAME = N'SupplierInvoicesSyncedAt' AND object_id = OBJECT_ID(N'dbo.UniMicroConfiguration'))
BEGIN
    ALTER TABLE [dbo].[UniMicroConfiguration] ADD SupplierInvoicesSyncedAt DATETIME NULL;
END
GO
