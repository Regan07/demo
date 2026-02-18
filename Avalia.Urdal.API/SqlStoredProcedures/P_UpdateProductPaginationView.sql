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
        OR TableName = 'ProductCategory' 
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
            Product.CategoryId,
            Product.UnitId,
            Product.IsActive,
            Product.StockItem,
            Product.InventoryItem,
            Product.IsForRent,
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
            ProductCategory.Name AS ProductCategoryName,
            ProductUnit.Name AS SaleUnitName,
            ProductSupplier.AlternativeProductNumber_1,
            ProductSupplier.AlternativeProductNumber_2,
            Supplier.Name AS SupplierName,
            ProductSupplier.ArticleNumber AS SupplierArticleNumber,
            ProductSupplier.ArticleName AS SupplierArticleName,
            ProductSupplier.SupplierPrice,
            ProductSupplier.SupplierId AS ProductSupplierId,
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
        LEFT JOIN ProductCategory ON ProductCategory.Id = Product.CategoryId
        LEFT JOIN ProductUnit ON ProductUnit.Id = Product.UnitId
        -- LEFT JOIN ProductUnit ON ProductUnit.Id = ((SELECT TOP(1) UnitMatrix.UnitId FROM UnitMatrix WHERE UnitMatrix.ProductId = Product.Id AND UnitMatrix.IsSaleUnit = 1))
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
            Target.CategoryId = Source.CategoryId,
            Target.UnitId = Source.UnitId,
            Target.IsActive = Source.IsActive,
            Target.StockItem = Source.StockItem,
            Target.InventoryItem = Source.InventoryItem,
            Target.IsForRent = Source.IsForRent,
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
            Target.ProductCategoryName = Source.ProductCategoryName,
            Target.SaleUnitName = Source.SaleUnitName,
            Target.AlternativeProductNumber_1 = Source.AlternativeProductNumber_1,
            Target.AlternativeProductNumber_2 = Source.AlternativeProductNumber_2,
            Target.SupplierName = Source.SupplierName,
            Target.SupplierArticleNumber = Source.SupplierArticleNumber,
            Target.SupplierArticleName = Source.SupplierArticleName,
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
            ProductId, Number, Name, ShortName, Description, Type, Group_Id, CategoryId, UnitId, IsActive,
            StockItem, InventoryItem, IsForRent, CertificateRequired, HS, COO, CostPrice, GrosMargin, SalesPrice,
            PriceValidFrom, VATId, SalesAccountId, Available, MinStock, OrderQty, Length, Width,
            Thickness, Weight, Radius, Area, MinLength, MinWidth, MinThickness, MaxLength, MaxWidth,
            MaxThickness, SalesPriceIncVat, IsPackage, Image, SharePoint_Link, SharePoint_Id,
            BatchRequired, Barcode, ProductGroupName, ProductGroupNumber, ProductCategoryName, SaleUnitName,
            AlternativeProductNumber_1, AlternativeProductNumber_2, SupplierName, SupplierArticleNumber,
            SupplierArticleName, SupplierPrice, ProductSupplierId, SalesAccountNumber, SalesAccountName, CostAccountId,
            CostAccountNumber, CostAccountName, IsFavorite, CreatedAt, UpdatedAt
        )
        VALUES (
            Source.ProductId, Source.Number, Source.Name, Source.ShortName, Source.Description, 
            Source.Type, Source.Group_Id, Source.CategoryId, Source.UnitId, Source.IsActive, Source.StockItem, 
            Source.InventoryItem, Source.IsForRent, Source.CertificateRequired, Source.HS, Source.COO, Source.CostPrice,
            Source.GrosMargin, Source.SalesPrice, Source.PriceValidFrom, Source.VATId, Source.SalesAccountId,
            Source.Available, Source.MinStock, Source.OrderQty, Source.Length, Source.Width,
            Source.Thickness, Source.Weight, Source.Radius, Source.Area, Source.MinLength, Source.MinWidth,
            Source.MinThickness, Source.MaxLength, Source.MaxWidth, Source.MaxThickness, Source.SalesPriceIncVat,
            Source.IsPackage, Source.Image, Source.SharePoint_Link, Source.SharePoint_Id, Source.BatchRequired,
            Source.Barcode, Source.ProductGroupName, Source.ProductGroupNumber, Source.ProductCategoryName, Source.SaleUnitName,
            Source.AlternativeProductNumber_1, Source.AlternativeProductNumber_2, Source.SupplierName,
            Source.SupplierArticleNumber, Source.SupplierArticleName, Source.SupplierPrice, Source.ProductSupplierId, Source.SalesAccountNumber,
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
    -- This assumes that the ProductGroup table has a unique constraint on Id
    -- and that it is used to group products
    UPDATE target
    SET target.ProductGroupName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.ProductGroupName 
									ELSE ''
                                  END,
        target.ProductGroupNumber = CASE 
                                      WHEN source.OperationType IN ('U', 'I') THEN source.ProductGroupNumber
									  ELSE ''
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

    -- Update materialized view based on changes in ProductCategory
    -- This assumes that the ProductCategory table has a unique constraint on Id
    -- and that it is used to group products
    UPDATE target
    SET target.ProductCategoryName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.ProductCategoryName 
									ELSE ''
                                  END,
        target.UpdatedAt = GETDATE()
    FROM ProductPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS ProductCategoryId,
            cl.OperationType,
            ProductCategory.Name AS ProductCategoryName
        FROM @UpdateChanges cl
        JOIN ProductCategory ON ProductCategory.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'ProductCategory'
    ) AS source ON target.CategoryId = source.ProductCategoryId;

    -- Update materialized view based on changes in SalesAccount
    -- This assumes that the SalesAccount table has a unique constraint on Id
    -- and that it is used to track sales accounts for products
    UPDATE target
    SET target.SalesAccountNumber = CASE 
                                      WHEN source.OperationType IN ('U', 'I') THEN source.SalesAccountNumber 
									  ELSE ''
                                    END,
        target.SalesAccountName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.SalesAccountName 
									ELSE ''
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
    -- This assumes that the CostAccount table has a unique constraint on Id
    -- and that it is used to track cost accounts for products
    UPDATE target
    SET target.CostAccountNumber = CASE 
                                     WHEN source.OperationType IN ('U', 'I') THEN source.CostAccountNumber 
									 ELSE ''
                                   END,
        target.CostAccountName = CASE 
                                   WHEN source.OperationType IN ('U', 'I') THEN source.CostAccountName 
								   ELSE ''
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
    -- This assumes that the ProductFavorite table has a unique constraint on ProductId
    -- and that it is used to track favorite products for the current user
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

	-- Update the materialized view based on the changes in 'Customer' table
    -- This assumes that the Customer table has a unique constraint on Id
    UPDATE target
			SET target.SupplierName = CASE 
										WHEN source.OperationType IN ('U', 'I') THEN source.SupplierName 
										ELSE ''
									 END
			FROM ProductPaginationView AS target
			JOIN (
				SELECT 
					et.Id AS SupplierId,
					et.Name AS SupplierName,
					cl.OperationType
				FROM Customer et
				JOIN @UpdateChanges cl ON et.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'Customer'
			) AS source ON target.ProductSupplierId = source.SupplierId;

    -- Update materialized view based on changes in ProductUnit (affects SaleUnitName)
    UPDATE target
    SET target.SaleUnitName = CASE 
                               WHEN source.OperationType IN ('U', 'I') THEN source.SaleUnitName 
							   ELSE ''
                             END,
        target.UpdatedAt = GETDATE()
    FROM ProductPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS ProductUnitId,
            cl.OperationType,
            ProductUnit.Name AS SaleUnitName
        FROM @UpdateChanges cl
        JOIN ProductUnit ON ProductUnit.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'ProductUnit'
    ) AS source ON target.UnitId = source.ProductUnitId;


    -- Update materialized view based on changes in ProductSupplier
    -- When ProductSupplier changes, refresh the supplier info by getting the main supplier for affected products
    UPDATE target
    SET
        target.AlternativeProductNumber_1 = source.AlternativeProductNumber_1,
        target.AlternativeProductNumber_2 = source.AlternativeProductNumber_2,
        target.SupplierName = source.SupplierName,
        target.SupplierArticleNumber = source.SupplierArticleNumber,
        target.SupplierArticleName = source.SupplierArticleName,
        target.SupplierPrice = source.SupplierPrice,
        target.ProductSupplierId = source.ProductSupplierId,
        target.UpdatedAt = GETDATE()
    FROM ProductPaginationView AS target
    JOIN (
        -- Get the main supplier for each affected product
        SELECT 
            ps.AlternativeProductNumber_1,
            ps.AlternativeProductNumber_2,
            s.Name AS SupplierName,
            ps.ArticleNumber AS SupplierArticleNumber,
            ps.ArticleName AS SupplierArticleName,
            ps.SupplierPrice,
            ps.SupplierId AS ProductSupplierId,
            ps.ProductId,
            ROW_NUMBER() OVER (PARTITION BY ps.ProductId ORDER BY ps.IsMain DESC, ps.Id ASC) AS RowNum
        FROM ProductSupplier ps
        LEFT JOIN Customer AS s ON ps.SupplierId = s.Id
        WHERE ps.ProductId IN (
            -- Get ProductIds for all changed ProductSupplier records
            SELECT DISTINCT ps2.ProductId
            FROM ProductSupplier ps2
            JOIN @UpdateChanges cl ON ps2.Id = cl.PrimaryKeyValue
            WHERE cl.TableName = 'ProductSupplier'
        )
    ) AS source ON target.ProductId = source.ProductId AND source.RowNum = 1;


    -- Clean up processed changes older than 5 minutes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE()) AND Processed = 1;
END;