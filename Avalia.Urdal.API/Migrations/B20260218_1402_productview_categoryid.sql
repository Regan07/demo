IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CategoryId'
          AND Object_ID = Object_ID(N'ProductPaginationView'))
BEGIN
    ALTER TABLE ProductPaginationView
    ADD CategoryId INT NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'ProductCategoryName'
          AND Object_ID = Object_ID(N'ProductPaginationView'))
BEGIN
    ALTER TABLE ProductPaginationView
    ADD ProductCategoryName VARCHAR(255) NULL;
END
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateProducts.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetProductPaginationTotalCount.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateProductsSimplified.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetProductPaginationTotalCountSimplified.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateProductsWithView.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateProductPaginationView.sql' ,0);

