-- Add VatChoice column to OfferPaginationView table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[OfferPaginationView]') AND name = 'VatChoice')
BEGIN
    ALTER TABLE [dbo].[OfferPaginationView]
    ADD [VatChoice] [nvarchar](100) NULL;
    
    PRINT 'Column [VatChoice] added to [OfferPaginationView] table successfully.';
END
ELSE
BEGIN
    PRINT 'Column [VatChoice] already exists in [OfferPaginationView] table.';
END
