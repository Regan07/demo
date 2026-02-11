-- Add IsInformation flag to OrderOverview table
-- This flag is used to mark information rows (section separators) that have no qty, price, etc.
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderOverview]') AND name = 'IsInformation')
BEGIN
    ALTER TABLE [dbo].[OrderOverview]
    ADD IsInformation BIT NULL DEFAULT 0;
END
GO

-- Add IsInformation flag to OrderProduct table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderProduct]') AND name = 'IsInformation')
BEGIN
    ALTER TABLE [dbo].[OrderProduct]
    ADD IsInformation BIT NULL DEFAULT 0;
END
GO

-- Add IsInformation flag to OfferOrderOverview table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OfferOrderOverview]') AND name = 'IsInformation')
BEGIN
    ALTER TABLE [dbo].[OfferOrderOverview]
    ADD IsInformation BIT NULL DEFAULT 0;
END
GO

-- Add IsInformation flag to OfferProduct table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OfferProduct]') AND name = 'IsInformation')
BEGIN
    ALTER TABLE [dbo].[OfferProduct]
    ADD IsInformation BIT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[InvoiceItem]') AND name = 'IsInformation')
BEGIN
    ALTER TABLE [dbo].[InvoiceItem]
    ADD IsInformation BIT NULL DEFAULT 0;
    
    PRINT 'Added IsInformation column to InvoiceItem table';
END
ELSE
BEGIN
    PRINT 'IsInformation column already exists in InvoiceItem table';
END
GO

-- Add IsInformation to InvoiceItemHistory table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[InvoiceItemHistory]') AND name = 'IsInformation')
BEGIN
    ALTER TABLE [dbo].[InvoiceItemHistory]
    ADD IsInformation BIT NULL DEFAULT 0;
    
    PRINT 'Added IsInformation column to InvoiceItemHistory table';
END
ELSE
BEGIN
    PRINT 'IsInformation column already exists in InvoiceItemHistory table';
END
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetInvoiceEHFResult.sql' ,0);


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetInvoiceItemsForERPSync.sql' ,0);
