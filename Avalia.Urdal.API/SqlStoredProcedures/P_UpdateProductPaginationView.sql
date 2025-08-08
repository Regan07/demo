CREATE OR ALTER PROCEDURE [dbo].[P_UpdateProductPaginationView]
AS
BEGIN
    
    -- Declare a temporary table to hold changes to be processed
    DECLARE @Changes TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    -- Insert relevant changes from ChangeLog into the temporary table
    INSERT INTO @Changes
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM ChangeLog
    WHERE Processed = 0 AND Purpose = 'product_pagination' AND
        (TableName = 'Product' 
        OR TableName = 'ProductGroup' 
        OR TableName = 'ProductUnit'
        OR TableName = 'ProductSupplier' 
        OR TableName = 'Customer' 
        OR TableName = 'SalesAccount'
        OR TableName = 'CostAccount'
        OR TableName = 'ProductFavorite'
        OR TableName = 'UnitMatrix'
        OR TableName = 'SystemConfiguration'
        );

    -- Mark processed changes
    UPDATE ChangeLog
    SET Processed = 1
    WHERE Processed = 0 AND Purpose = 'product_pagination';

    -- Declare temporary tables to hold changes to be processed
    DECLARE @UpdateChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    DECLARE @DeleteChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    -- Insert relevant changes from ChangeLog into temporary tables
    INSERT INTO @UpdateChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType = 'U';

    INSERT INTO @DeleteChanges
    SELECT ChangeID, TableName, OperationType , PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType = 'D';

    -- Deduplicate and process insertions and updates
    ;WITH DeduplicatedChanges AS (
        SELECT 
            Product.Id AS ProductId,
            Product.Number,
            Product.Name,
            Product.ShortName,
            Product.Description,
            Product.Type,
            Product.Group_Id,
            Product.UnitId,
            Product.IsActive,
            Product.StockItem,
            Product.InventoryItem,
            Product.CertificateRequired,
            Product.HS,
            Product.COO,
            Product.CostPrice,
            Product.GrosMargin,
            Product.SalesPrice,
            Product.PriceValidFrom,
            Product.VATId,
            Product.SalesAccountId,
            Product.Available,
            Product.MinStock,
            Product.OrderQty,
            Product.Length,
            Product.Width,
            Product.Thickness,
            Product.Weight,
            Product.Radius,
            Product.Area,
            Product.MinLength,
            Product.MinWidth,
            Product.MinThickness,
            Product.MaxLength,
            Product.MaxWidth,
            Product.MaxThickness,
            Product.SalesPriceIncVat,
            Product.IsPackage,
            Product.Image,
            Product.SharePoint_Link,
            Product.SharePoint_Id,
            Product.BatchRequired,
            Product.Barcode,
            Product.CreatedAt,
            
            -- Related entity fields
            ProductGroup.Name AS ProductGroupName,
            ProductGroup.Number AS ProductGroupNumber,
            ProductUnit.Name AS SaleUnitName,
            ProductSupplier.AlternativeProductNumber_1,
            ProductSupplier.AlternativeProductNumber_2,
            Supplier.Name AS SupplierName,
            ProductSupplier.ArticleNumber AS SupplierArticleNumber,
            ProductSupplier.SupplierPrice,
            ProductSupplier.Id AS ProductSupplierId,
            SalesAccount.AccountNumber AS SalesAccountNumber,
            SalesAccount.Name AS SalesAccountName,
            Product.CostAccountId,
            CostAccount.AccountNumber AS CostAccountNumber,
            CostAccount.Name AS CostAccountName,
            ProductFavorite.ProductId AS IsFavorite,
            cl.OperationType,
            
            ROW_NUMBER() OVER (PARTITION BY Product.Id ORDER BY cl.ChangeTimestamp DESC) AS RowNum
        FROM Product
        JOIN @UpdateChanges cl ON Product.Id = cl.PrimaryKeyValue
        LEFT JOIN ProductGroup ON ProductGroup.Id = Product.Group_Id AND ProductGroup.IsActive = 1
        LEFT JOIN ProductUnit ON ProductUnit.Id = ((SELECT TOP(1) UnitMatrix.UnitId FROM UnitMatrix WHERE UnitMatrix.ProductId = Product.Id AND UnitMatrix.IsSaleUnit = 1))
        LEFT JOIN ProductSupplier ON ProductSupplier.Id = ((SELECT TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id ORDER BY ProductSupplier.IsMain DESC))
        LEFT JOIN Customer AS Supplier ON ProductSupplier.SupplierId = Supplier.Id
        LEFT JOIN SalesAccount ON SalesAccount.Id = Product.SalesAccountId
        LEFT JOIN CostAccount ON CostAccount.Id = Product.CostAccountId
        LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = Product.Id
        WHERE cl.TableName = 'Product'
    )
    -- MERGE statement for Product updates and inserts
    MERGE ProductPaginationView AS Target
    USING (
        SELECT *
        FROM DeduplicatedChanges
        WHERE RowNum = 1
    ) AS Source
    ON Target.ProductId = Source.ProductId
    WHEN MATCHED AND Source.OperationType = 'U'
        THEN UPDATE SET 
            Target.Number = Source.Number,
            Target.Name = Source.Name,
            Target.ShortName = Source.ShortName,
            Target.Description = Source.Description,
            Target.Type = Source.Type,
            Target.Group_Id = Source.Group_Id,
            Target.UnitId = Source.UnitId,
            Target.IsActive = Source.IsActive,
            Target.StockItem = Source.StockItem,
            Target.InventoryItem = Source.InventoryItem,
            Target.CertificateRequired = Source.CertificateRequired,
            Target.HS = Source.HS,
            Target.COO = Source.COO,
            Target.CostPrice = Source.CostPrice,
            Target.GrosMargin = Source.GrosMargin,
            Target.SalesPrice = Source.SalesPrice,
            Target.PriceValidFrom = Source.PriceValidFrom,
            Target.VATId = Source.VATId,
            Target.SalesAccountId = Source.SalesAccountId,
            Target.Available = Source.Available,
            Target.MinStock = Source.MinStock,
            Target.OrderQty = Source.OrderQty,
            Target.Length = Source.Length,
            Target.Width = Source.Width,
            Target.Thickness = Source.Thickness,
            Target.Weight = Source.Weight,
            Target.Radius = Source.Radius,
            Target.Area = Source.Area,
            Target.MinLength = Source.MinLength,
            Target.MinWidth = Source.MinWidth,
            Target.MinThickness = Source.MinThickness,
            Target.MaxLength = Source.MaxLength,
            Target.MaxWidth = Source.MaxWidth,
            Target.MaxThickness = Source.MaxThickness,
            Target.SalesPriceIncVat = Source.SalesPriceIncVat,
            Target.IsPackage = Source.IsPackage,
            Target.Image = Source.Image,
            Target.SharePoint_Link = Source.SharePoint_Link,
            Target.SharePoint_Id = Source.SharePoint_Id,
            Target.BatchRequired = Source.BatchRequired,
            Target.Barcode = Source.Barcode,
            Target.ProductGroupName = Source.ProductGroupName,
            Target.ProductGroupNumber = Source.ProductGroupNumber,
            Target.SaleUnitName = Source.SaleUnitName,
            Target.AlternativeProductNumber_1 = Source.AlternativeProductNumber_1,
            Target.AlternativeProductNumber_2 = Source.AlternativeProductNumber_2,
            Target.SupplierName = Source.SupplierName,
            Target.SupplierArticleNumber = Source.SupplierArticleNumber,
            Target.SupplierPrice = Source.SupplierPrice,
            Target.ProductSupplierId = Source.ProductSupplierId,
            Target.SalesAccountNumber = Source.SalesAccountNumber,
            Target.SalesAccountName = Source.SalesAccountName,
            Target.CostAccountId = Source.CostAccountId,
            Target.CostAccountNumber = Source.CostAccountNumber,
            Target.CostAccountName = Source.CostAccountName,
            Target.IsFavorite = Source.IsFavorite,
            Target.UpdatedAt = GETDATE()

    WHEN NOT MATCHED BY TARGET
        THEN INSERT (
            ProductId, Number, Name, ShortName, Description, Type, Group_Id, UnitId, IsActive,
            StockItem, InventoryItem, CertificateRequired, HS, COO, CostPrice, GrosMargin, SalesPrice,
            PriceValidFrom, VATId, SalesAccountId, Available, MinStock, OrderQty, Length, Width,
            Thickness, Weight, Radius, Area, MinLength, MinWidth, MinThickness, MaxLength, MaxWidth,
            MaxThickness, SalesPriceIncVat, IsPackage, Image, SharePoint_Link, SharePoint_Id,
            BatchRequired, Barcode, ProductGroupName, ProductGroupNumber, SaleUnitName,
            AlternativeProductNumber_1, AlternativeProductNumber_2, SupplierName, SupplierArticleNumber,
            SupplierPrice, ProductSupplierId, SalesAccountNumber, SalesAccountName, CostAccountId,
            CostAccountNumber, CostAccountName, IsFavorite, CreatedAt, UpdatedAt
        )
        VALUES (
            Source.ProductId, Source.Number, Source.Name, Source.ShortName, Source.Description, 
            Source.Type, Source.Group_Id, Source.UnitId, Source.IsActive, Source.StockItem, 
            Source.InventoryItem, Source.CertificateRequired, Source.HS, Source.COO, Source.CostPrice,
            Source.GrosMargin, Source.SalesPrice, Source.PriceValidFrom, Source.VATId, Source.SalesAccountId,
            Source.Available, Source.MinStock, Source.OrderQty, Source.Length, Source.Width,
            Source.Thickness, Source.Weight, Source.Radius, Source.Area, Source.MinLength, Source.MinWidth,
            Source.MinThickness, Source.MaxLength, Source.MaxWidth, Source.MaxThickness, Source.SalesPriceIncVat,
            Source.IsPackage, Source.Image, Source.SharePoint_Link, Source.SharePoint_Id, Source.BatchRequired,
            Source.Barcode, Source.ProductGroupName, Source.ProductGroupNumber, Source.SaleUnitName,
            Source.AlternativeProductNumber_1, Source.AlternativeProductNumber_2, Source.SupplierName,
            Source.SupplierArticleNumber, Source.SupplierPrice, Source.ProductSupplierId, Source.SalesAccountNumber,
            Source.SalesAccountName, Source.CostAccountId, Source.CostAccountNumber, Source.CostAccountName,
            Source.IsFavorite, Source.CreatedAt, GETDATE()
        );

    -- Handle Product deletions
    MERGE ProductPaginationView AS Target
    USING (
        SELECT 
            cl.PrimaryKeyValue AS ProductId,
            cl.OperationType AS OperationType
        FROM @DeleteChanges cl
        WHERE cl.TableName = 'Product'
    ) AS Source
    ON Target.ProductId = Source.ProductId
    WHEN MATCHED AND Source.OperationType = 'D'
        THEN DELETE;

    -- Update materialized view based on changes in ProductGroup
    UPDATE target
    SET target.ProductGroupName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.ProductGroupName 
                                  END,
        target.ProductGroupNumber = CASE 
                                      WHEN source.OperationType IN ('U', 'I') THEN source.ProductGroupNumber 
                                    END,
        target.UpdatedAt = GETDATE()
    FROM ProductPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS ProductGroupId,
            cl.OperationType,
            ProductGroup.Name AS ProductGroupName,
            ProductGroup.Number AS ProductGroupNumber
        FROM @UpdateChanges cl
        JOIN ProductGroup ON ProductGroup.Id = cl.PrimaryKeyValue AND ProductGroup.IsActive = 1
        WHERE cl.TableName = 'ProductGroup'
    ) AS source ON target.Group_Id = source.ProductGroupId;

    -- Update materialized view based on changes in SalesAccount
    UPDATE target
    SET target.SalesAccountNumber = CASE 
                                      WHEN source.OperationType IN ('U', 'I') THEN source.SalesAccountNumber 
                                    END,
        target.SalesAccountName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.SalesAccountName 
                                  END,
        target.UpdatedAt = GETDATE()
    FROM ProductPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS SalesAccountId,
            cl.OperationType,
            SalesAccount.AccountNumber AS SalesAccountNumber,
            SalesAccount.Name AS SalesAccountName
        FROM @UpdateChanges cl
        JOIN SalesAccount ON SalesAccount.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'SalesAccount'
    ) AS source ON target.SalesAccountId = source.SalesAccountId;

    -- Update materialized view based on changes in CostAccount
    UPDATE target
    SET target.CostAccountNumber = CASE 
                                     WHEN source.OperationType IN ('U', 'I') THEN source.CostAccountNumber 
                                   END,
        target.CostAccountName = CASE 
                                   WHEN source.OperationType IN ('U', 'I') THEN source.CostAccountName 
                                 END,
        target.UpdatedAt = GETDATE()
    FROM ProductPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS CostAccountId,
            cl.OperationType,
            CostAccount.AccountNumber AS CostAccountNumber,
            CostAccount.Name AS CostAccountName
        FROM @UpdateChanges cl
        JOIN CostAccount ON CostAccount.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'CostAccount'
    ) AS source ON target.CostAccountId = source.CostAccountId;

    -- Update materialized view based on changes in ProductFavorite
    MERGE ProductPaginationView AS target
    USING (
        SELECT 
            ProductFavorite.ProductId,
            cl.OperationType,
            ProductFavorite.ProductId AS IsFavorite
        FROM @UpdateChanges cl
        JOIN ProductFavorite ON ProductFavorite.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'ProductFavorite'
    ) AS source
    ON target.ProductId = source.ProductId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.IsFavorite = source.IsFavorite,
            target.UpdatedAt = GETDATE();

    -- Update materialized view based on changes in UnitMatrix (affects SaleUnitName)
    MERGE ProductPaginationView AS target
    USING (
        SELECT TOP(1) 
            ProductUnit.Name AS SaleUnitName,
            UnitMatrix.ProductId,
            (SELECT TOP 1 OperationType FROM @Changes) AS OperationType 
        FROM UnitMatrix
        JOIN ProductUnit ON ProductUnit.Id = UnitMatrix.UnitId
        WHERE UnitMatrix.ProductId = (SELECT UnitMatrix.ProductId FROM UnitMatrix um
                                     JOIN @Changes cl ON um.Id = cl.PrimaryKeyValue
                                     WHERE cl.TableName = 'UnitMatrix') 
              AND UnitMatrix.IsSaleUnit = 1
    ) AS source
    ON target.ProductId = source.ProductId 
    WHEN MATCHED THEN
        UPDATE SET 
            target.SaleUnitName = CASE 
                                   WHEN source.OperationType IN ('U', 'I') THEN source.SaleUnitName 
                                   ELSE target.SaleUnitName
                                 END,
            target.UpdatedAt = GETDATE();

    -- Update materialized view based on changes in UnitMatrix that affect ProductSupplier relationships
    MERGE ProductPaginationView AS target
    USING (
        SELECT TOP(1) 
            ProductSupplier.AlternativeProductNumber_1,
            ProductSupplier.AlternativeProductNumber_2,
            Supplier.Name AS SupplierName,
            ProductSupplier.ArticleNumber AS SupplierArticleNumber,
            ProductSupplier.SupplierPrice,
            ProductSupplier.Id AS ProductSupplierId,
            ProductSupplier.ProductId,
            (SELECT TOP 1 OperationType FROM @Changes) AS OperationType 
        FROM ProductSupplier
        LEFT JOIN Customer AS Supplier ON ProductSupplier.SupplierId = Supplier.Id
        WHERE ProductSupplier.ProductId = (SELECT ProductSupplier.ProductId FROM ProductSupplier ps
                                          JOIN @Changes cl ON ps.Id = cl.PrimaryKeyValue
                                          WHERE cl.TableName = 'ProductSupplier') 
        ORDER BY ProductSupplier.IsMain DESC
    ) AS source
    ON target.ProductId = source.ProductId 
    WHEN MATCHED THEN
        UPDATE SET 
            target.AlternativeProductNumber_1 = CASE 
                                                  WHEN source.OperationType IN ('U', 'I') THEN source.AlternativeProductNumber_1 
                                                  ELSE target.AlternativeProductNumber_1
                                                END,
            target.AlternativeProductNumber_2 = CASE 
                                                  WHEN source.OperationType IN ('U', 'I') THEN source.AlternativeProductNumber_2 
                                                  ELSE target.AlternativeProductNumber_2
                                                END,
            target.SupplierName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.SupplierName 
                                    ELSE target.SupplierName
                                  END,
            target.SupplierArticleNumber = CASE 
                                             WHEN source.OperationType IN ('U', 'I') THEN source.SupplierArticleNumber 
                                             ELSE target.SupplierArticleNumber
                                           END,
            target.SupplierPrice = CASE 
                                     WHEN source.OperationType IN ('U', 'I') THEN source.SupplierPrice 
                                     ELSE target.SupplierPrice
                                   END,
            target.ProductSupplierId = CASE 
                                         WHEN source.OperationType IN ('U', 'I') THEN source.ProductSupplierId 
                                         ELSE target.ProductSupplierId
                                       END,
            target.UpdatedAt = GETDATE();

    -- Clean up processed changes older than 5 minutes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE()) AND Processed = 1;
END;
