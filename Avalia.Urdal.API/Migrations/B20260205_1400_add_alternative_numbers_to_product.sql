-- Migration: Move AlternativeNumbers to separate ProductAlternative table
-- Date: 2025-02-05 14:00
-- Description: Remove AlternativeNumbers from Product table and create ProductAlternative table for normalized storage

-- Remove AlternativeNumbers column from Product table if it exists
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'AlternativeNumbers' AND Object_ID = Object_ID(N'Product'))
BEGIN
    ALTER TABLE Product
    DROP COLUMN AlternativeNumbers;
END;

-- Remove AlternativeNumbers column from ProductPaginationView table if it exists
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'AlternativeNumbers' AND Object_ID = Object_ID(N'ProductPaginationView'))
BEGIN
    ALTER TABLE ProductPaginationView
    DROP COLUMN AlternativeNumbers;
END;

-- Create new ProductAlternative table
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE Name = N'ProductAlternative')
BEGIN
    CREATE TABLE [dbo].[ProductAlternative] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ProductId] INT NOT NULL,
        [Number] NVARCHAR(255) NULL,
        [AlternativeProductId] INT NULL,
        [RelationType] VARCHAR(25) NOT NULL,
        [CreatedOn] DATETIME NULL DEFAULT GETDATE(),
        [CreatedBy] INT NULL
    );

    -- Create indexes for better query performance
    CREATE NONCLUSTERED INDEX [IX_ProductAlternative_ProductId] 
        ON [dbo].[ProductAlternative] ([ProductId]);
    
    CREATE NONCLUSTERED INDEX [IX_ProductAlternative_AlternativeProductId] 
        ON [dbo].[ProductAlternative] ([AlternativeProductId]);
    
    CREATE NONCLUSTERED INDEX [IX_ProductAlternative_Number] 
        ON [dbo].[ProductAlternative] ([Number]);
END;

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_SearchForProduct.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_SearchForProductSimplified.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetProductPaginationTotalCount.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateProductsWithView.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateProductPaginationView.sql' ,0);