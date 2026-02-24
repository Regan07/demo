BEGIN
    -- Update existing records in ProductPaginationView with CategoryId data
    -- Using the same logic as P_UpdateProductPaginationView procedure
    UPDATE ppv
    SET ppv.CategoryId = p.CategoryId,
        ppv.UpdatedAt = GETDATE()
    FROM ProductPaginationView ppv
    INNER JOIN Product p ON p.Id = ppv.ProductId
END

GO

BEGIN
    -- Update existing records in ProductPaginationView with ProductCategoryName data
    -- Using the same logic as P_UpdateProductPaginationView procedure
    UPDATE ppv
    SET ppv.ProductCategoryName = pc.Name,
        ppv.UpdatedAt = GETDATE()
    FROM ProductPaginationView ppv
    INNER JOIN ProductCategory pc ON pc.Id = ppv.CategoryId
END

GO