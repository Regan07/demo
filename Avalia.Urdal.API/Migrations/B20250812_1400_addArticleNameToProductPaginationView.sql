-- Add ArticleName column to ProductPaginationView table for improved product supplier article name search
-- This column will store the ArticleName from ProductSupplier table for faster lookups

-- Add the ArticleName column to ProductPaginationView table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ProductPaginationView]') AND name = 'SupplierArticleName')
BEGIN
    ALTER TABLE [dbo].[ProductPaginationView] 
    ADD [SupplierArticleName] [varchar](255) NULL;
END