-- Migration: Add AlternativeNumbers field to Product and ProductPaginationView
-- Date: 2025-02-05 14:00
-- Description: Add varchar(max) column AlternativeNumbers to Product table and ProductPaginationView

-- Add column to Product table
ALTER TABLE Product
ADD AlternativeNumbers VARCHAR(MAX) NULL;

-- Add column to ProductPaginationView (if it's a view, recreate it or add to underlying table)
-- Note: If ProductPaginationView is a view, the underlying table needs this column
-- If there's a ProductPaginationView table, add it here:
IF OBJECT_ID('ProductPaginationView', 'U') IS NOT NULL
BEGIN
    ALTER TABLE ProductPaginationView
    ADD AlternativeNumbers VARCHAR(MAX) NULL;
END;


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateProductsWithView.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateProductPaginationView.sql' ,0);
