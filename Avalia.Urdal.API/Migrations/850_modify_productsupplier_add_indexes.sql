IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_productsupplier_articlenumber' AND object_id = OBJECT_ID('ProductSupplier'))
BEGIN
    CREATE INDEX idx_productsupplier_articlenumber ON ProductSupplier (ArticleNumber);
    PRINT 'Index idx_productsupplier_articlenumber created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_productsupplier_articlenumber already exists.';
END

GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_productsupplier_articlename' AND object_id = OBJECT_ID('ProductSupplier'))
BEGIN
    CREATE INDEX idx_productsupplier_articlename ON ProductSupplier (ArticleName);
    PRINT 'Index idx_productsupplier_articlename created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_productsupplier_articlename already exists.';
END

GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_productsupplier_alternativeproductnumber_1' AND object_id = OBJECT_ID('ProductSupplier'))
BEGIN
    CREATE INDEX idx_productsupplier_alternativeproductnumber_1 ON ProductSupplier (AlternativeProductNumber_1);
    PRINT 'Index idx_productsupplier_alternativeproductnumber_1 created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_productsupplier_alternativeproductnumber_1 already exists.';
END

GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_productsupplier_alternativeproductnumber_2' AND object_id = OBJECT_ID('ProductSupplier'))
BEGIN
    CREATE INDEX idx_productsupplier_alternativeproductnumber_2 ON ProductSupplier (AlternativeProductNumber_2);
    PRINT 'Index idx_productsupplier_alternativeproductnumber_2 created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_productsupplier_alternativeproductnumber_2 already exists.';
END

GO