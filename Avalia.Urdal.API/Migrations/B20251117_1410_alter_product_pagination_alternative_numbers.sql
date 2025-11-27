IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ProductPaginationView]') AND name = 'AlternativeProductNumber_1')
BEGIN
    ALTER TABLE [dbo].[ProductPaginationView]
    ALTER COLUMN AlternativeProductNumber_1 VARCHAR(255) NULL;
END

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ProductPaginationView]') AND name = 'AlternativeProductNumber_2')
BEGIN
    ALTER TABLE [dbo].[ProductPaginationView]
    ALTER COLUMN AlternativeProductNumber_2 VARCHAR(255) NULL;
END
