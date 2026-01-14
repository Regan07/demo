-- Add VatChoice column to OrderPaginationView table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[OrderPaginationView]') AND name = 'VatChoice')
BEGIN
    ALTER TABLE [dbo].[OrderPaginationView]
    ADD [VatChoice] [varchar](100) NULL;
    
    PRINT 'Column [VatChoice] added to [OrderPaginationView] table successfully.';
END
ELSE
BEGIN
    PRINT 'Column [VatChoice] already exists in [OrderPaginationView] table.';
END
