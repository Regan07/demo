-- Add Parent_Row column to OrderProduct table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderProduct]') AND name = 'Parent_Row')
BEGIN
    ALTER TABLE [dbo].[OrderProduct]
    ADD [Parent_Row] INT NULL;
    
    PRINT 'Parent_Row column added to OrderProduct table';
END
ELSE
BEGIN
    PRINT 'Parent_Row column already exists in OrderProduct table';
END
GO

-- Add Parent_Row column to OfferProduct table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OfferProduct]') AND name = 'Parent_Row')
BEGIN
    ALTER TABLE [dbo].[OfferProduct]
    ADD [Parent_Row] INT NULL;
    
    PRINT 'Parent_Row column added to OfferProduct table';
END
ELSE
BEGIN
    PRINT 'Parent_Row column already exists in OfferProduct table';
END
GO
