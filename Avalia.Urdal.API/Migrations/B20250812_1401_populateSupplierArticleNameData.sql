-- Populate SupplierArticleName column in ProductPaginationView table with existing data
-- This migration updates all existing records to include the ArticleName from ProductSupplier table

BEGIN
    -- Update existing records in ProductPaginationView with SupplierArticleName data
    -- Using the same logic as P_UpdateProductPaginationView procedure
    UPDATE ppv
    SET SupplierArticleName = ps.ArticleName,
        UpdatedAt = GETDATE()
    FROM ProductPaginationView ppv
    LEFT JOIN (
        SELECT 
            ps.ProductId,
            ps.ArticleName,
            ROW_NUMBER() OVER(PARTITION BY ps.ProductId ORDER BY ps.IsMain DESC, ps.Id) AS RowNum
        FROM ProductSupplier ps
        WHERE ps.ArticleName IS NOT NULL
    ) ps ON ppv.ProductId = ps.ProductId AND ps.RowNum = 1
    WHERE ppv.SupplierArticleName IS NULL
        AND ps.ArticleName IS NOT NULL;
END
