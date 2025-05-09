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
		(  TableName = 'Product' 
		OR TableName = 'Customer' 
		OR TableName = 'SalesAccount' 
		OR TableName = 'CostAccount' 
		OR TableName = 'ProductGroup' 
		OR TableName = 'ProductSupplier');

	 -- Mark processed changes
    UPDATE ChangeLog
    SET Processed = 1
    WHERE ChangeLog.ChangeID IN (Select [@Changes].ChangeID from @Changes)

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
            p.Id AS ProductId,
            p.Number,
            p.Name,
            p.Type,
            p.Group_Id,
            p.UnitId,
			p.TypeId,
            p.IsActive,
            p.CostPrice,
            p.GrosMargin,
            p.SalesPrice,
            p.PriceValidFrom,
            p.VATId,
            p.SalesAccountId,
            p.SalesPriceIncVat,
            p.IsPackage,
            p.BatchRequired,
            p.Barcode,
            p.Supplier_Id,
            pg.Name AS ProductGroupName,
            pg.Number AS ProductGroupNumber,
            c.Name AS SupplierName,
            ps.AlternativeProductNumber_1,
            ps.AlternativeProductNumber_2,
            ps.ArticleNumber AS SupplierArticleNumber,
            ps.SupplierPrice,
            ps.Id AS ProductSupplierId,
            sa.AccountNumber AS SalesAccountNumber,
            sa.Name AS SalesAccountName,
            p.CostAccountId,
            ca.AccountNumber AS CostAccountNumber,
            ca.Name AS CostAccountName,
            'U' AS OperationType,
            ROW_NUMBER() OVER (PARTITION BY p.Id ORDER BY cl.ChangeTimestamp DESC) AS RowNum
        FROM Product p
        JOIN @UpdateChanges cl ON p.Id = cl.PrimaryKeyValue
        LEFT JOIN SalesAccount sa ON sa.Id = p.SalesAccountId
        LEFT JOIN CostAccount ca ON ca.Id = p.CostAccountId
        LEFT JOIN ProductGroup pg ON pg.Id = p.Group_Id AND pg.IsActive = 1
        LEFT JOIN ProductSupplier ps ON ps.Id = (
            SELECT TOP(1) ps_inner.Id 
            FROM ProductSupplier ps_inner 
            WHERE ps_inner.ProductId = p.Id 
            ORDER BY ps_inner.IsMain DESC
        )
        LEFT JOIN Customer c ON ps.SupplierId = c.Id
		WHERE cl.TableName = 'Product'
    )
	-- The correct placement of the MERGE statement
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
			Target.Type = Source.Type,
			Target.Group_Id = Source.Group_Id,
			Target.UnitId = Source.UnitId,
			Target.TypeId = Source.TypeId,
			Target.IsActive = Source.IsActive,
			Target.CostPrice = Source.CostPrice,
			Target.GrosMargin = Source.GrosMargin,
			Target.SalesPrice = Source.SalesPrice,
			Target.PriceValidFrom = Source.PriceValidFrom,
			Target.VATId = Source.VATId,
			Target.SalesAccountId = Source.SalesAccountId,
			Target.SalesPriceIncVat = Source.SalesPriceIncVat,
			Target.IsPackage = Source.IsPackage,
			Target.Barcode = Source.Barcode,
			Target.Supplier_Id = Source.Supplier_Id,
			Target.ProductGroupName = Source.ProductGroupName,
			Target.ProductGroupNumber = Source.ProductGroupNumber,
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
			Target.CostAccountName = Source.CostAccountName
	WHEN NOT MATCHED BY TARGET
		THEN INSERT (
			ProductId, Number, Name, Type, Group_Id, UnitId, TypeId, IsActive, 
			CostPrice, GrosMargin, SalesPrice, PriceValidFrom, VATId, 
			SalesAccountId, SalesPriceIncVat, IsPackage, Barcode, 
			Supplier_Id, ProductGroupName, ProductGroupNumber, 
			AlternativeProductNumber_1, AlternativeProductNumber_2, 
			SupplierName, SupplierArticleNumber, SupplierPrice, 
			ProductSupplierId, SalesAccountNumber, SalesAccountName, 
			CostAccountId, CostAccountNumber, CostAccountName
		)
		VALUES (
			Source.ProductId, Source.Number, Source.Name, Source.Type, 
			Source.Group_Id, Source.UnitId, Source.TypeId, Source.IsActive, 
			Source.CostPrice, Source.GrosMargin, Source.SalesPrice, 
			Source.PriceValidFrom, Source.VATId, Source.SalesAccountId, 
			Source.SalesPriceIncVat, Source.IsPackage, Source.Barcode, 
			Source.Supplier_Id, Source.ProductGroupName, Source.ProductGroupNumber, 
			Source.AlternativeProductNumber_1, Source.AlternativeProductNumber_2, 
			Source.SupplierName, Source.SupplierArticleNumber, Source.SupplierPrice, 
			Source.ProductSupplierId, Source.SalesAccountNumber, Source.SalesAccountName, 
			Source.CostAccountId, Source.CostAccountNumber, Source.CostAccountName
		);
        
    -- Process deletions
    MERGE ProductPaginationView AS Target
    USING (
        SELECT 
            p.Id AS ProductId,
            cl.OperationType AS OperationType
        FROM Product p
        JOIN @DeleteChanges cl ON p.Id = cl.PrimaryKeyValue
		WHERE cl.TableName = 'Product'
    ) AS Source
    ON Target.ProductId = Source.ProductId
    WHEN MATCHED AND Source.OperationType = 'D'
        THEN DELETE;

	-- Update the materialized view based on the changes in 'Customer'
    MERGE ProductPaginationView AS target
    USING (
        SELECT c.Id as CustomerId, c.Name as CustomerName, cl.OperationType
        FROM Customer c
        JOIN @Changes cl ON c.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'Customer'
    ) AS source
    ON target.Supplier_Id = source.CustomerId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.SupplierName = source.CustomerName
    WHEN MATCHED AND source.OperationType = 'D'
        THEN DELETE;

	-- Update the materialized view based on the changes in 'SalesAccount'
    MERGE ProductPaginationView AS target
    USING (
        SELECT sa.Id as SaleAccountId, sa.AccountNumber AS SalesAccountNumber,
            sa.Name AS SalesAccountName, cl.OperationType
        FROM SalesAccount sa
        JOIN @Changes cl ON sa.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'SalesAccount'
    ) AS source
    ON target.SalesAccountId = source.SaleAccountId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.SalesAccountNumber = source.SalesAccountNumber,
			target.SalesAccountName = source.SalesAccountName
    WHEN MATCHED AND source.OperationType = 'D'
        THEN DELETE;

	-- Update the materialized view based on the changes in 'CostAccount'
    MERGE ProductPaginationView AS target
    USING (
        SELECT ca.Id as CostAccountId,
            ca.AccountNumber AS CostAccountNumber,
            ca.Name AS CostAccountName, cl.OperationType
        FROM CostAccount ca
        JOIN @Changes cl ON ca.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'CostAccount'
    ) AS source
    ON target.CostAccountId = source.CostAccountId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.CostAccountNumber = source.CostAccountNumber,
			target.CostAccountName = source.CostAccountName
    WHEN MATCHED AND source.OperationType = 'D'
        THEN DELETE;

	-- Update the materialized view based on the changes in 'ProductSupplier'
    MERGE ProductPaginationView AS target
    USING (
        SELECT ps.Id AS ProductSupplierId, ps.AlternativeProductNumber_1,
            ps.AlternativeProductNumber_2,
            ps.ArticleNumber AS SupplierArticleNumber,
            ps.SupplierPrice,
            cl.OperationType
        FROM ProductSupplier ps
        JOIN @Changes cl ON ps.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'ProductSupplier'
    ) AS source
    ON target.ProductSupplierId = source.ProductSupplierId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.AlternativeProductNumber_1 = source.AlternativeProductNumber_1,
			target.AlternativeProductNumber_2 = source.AlternativeProductNumber_2,
			target.SupplierArticleNumber = source.SupplierArticleNumber,
			target.SupplierPrice = source.SupplierPrice
    WHEN MATCHED AND source.OperationType = 'D'
        THEN DELETE;

	-- Clean up processed changes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE());
END;
