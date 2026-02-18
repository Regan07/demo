CREATE OR ALTER PROCEDURE [dbo].[P_PaginateProductsWithView]
    -- Add the parameters for the stored procedure here
    @groupId int,
    @whatToShow int,
    @supplierId int,
    @isMainSupplier int,
    @status int,
    @search varchar(255),
    @offset int,
    @limit int,
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @isfavorite int,
    @isStockItem int,
    @isForRent int,
    @type nvarchar(255),
    @userid int,
    @hasReplacement int = 0,
    @isReplacement int = 0,
    @hasAlternatives int = 0,
    @categoryId int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    DECLARE @SqlQuery NVARCHAR(MAX);
    DECLARE @CountQuery NVARCHAR(MAX);
    DECLARE @CommonSearchQuery NVARCHAR(MAX);
    DECLARE @CTEQuery NVARCHAR(MAX);
    DECLARE @AlternativeNumbersEnabled BIT = 0;

    -- Check if AlternativeNumbers field is enabled in FieldCustomization
    IF EXISTS (
        SELECT 1 
        FROM FieldCustomization 
        WHERE FieldName = 'alternativenumbers' AND Module = 'product' AND IsVisible = 1
    )
    BEGIN
        SET @AlternativeNumbersEnabled = 1;
    END

    -- CTEs for ProductAlternative filtering (only if feature is enabled)
    IF @AlternativeNumbersEnabled = 1
    BEGIN
        SET @CTEQuery = '
        ;WITH CTE_HasReplacement AS (
        -- Products that have replacement entries (scrap or replaced_by_stock)
        SELECT DISTINCT ProductId
        FROM ProductAlternative
        WHERE RelationType IN (''replaced_by_scrap'', ''replaced_by_stock'')
    ),
    CTE_IsReplacement AS (
        -- Products that are used as replacements for other products
        SELECT DISTINCT AlternativeProductId AS ProductId
        FROM ProductAlternative
        WHERE AlternativeProductId IS NOT NULL
          AND RelationType IN (''replaced_by_scrap'', ''replaced_by_stock'')
    ),
    CTE_HasAlternatives AS (
        -- Products that have alternative entries
        SELECT DISTINCT
            PA.ProductId,
            1 AS HasAlts
        FROM ProductAlternative PA
        LEFT JOIN Product Alt ON PA.AlternativeProductId = Alt.Id
        WHERE PA.RelationType = ''alternative''
            AND (PA.AlternativeProductId IS NULL OR Alt.IsActive = 1)
    ),
    CTE_AlternativeNumbersSearch AS (
        -- Products that have alternatives matching the search term
        SELECT DISTINCT PA.ProductId
        FROM ProductAlternative PA
        LEFT JOIN Product Alt ON PA.AlternativeProductId = Alt.Id
        WHERE (
            (PA.AlternativeProductId IS NOT NULL AND Alt.Number LIKE ''%''+@search+''%'')
            OR (PA.Number IS NOT NULL AND PA.Number LIKE ''%''+@search+''%'')
        )
    )
        '
    END
    ELSE
    BEGIN
        -- Empty CTEs when feature is disabled
        SET @CTEQuery = '
        ;WITH CTE_HasReplacement AS (SELECT NULL AS ProductId WHERE 1 = 0),
        CTE_IsReplacement AS (SELECT NULL AS ProductId WHERE 1 = 0),
        CTE_HasAlternatives AS (SELECT NULL AS ProductId, NULL AS HasAlts WHERE 1 = 0),
        CTE_AlternativeNumbersSearch AS (SELECT NULL AS ProductId WHERE 1 = 0)
        '
    END

    -- COMMON SEARCH QUERY using the materialized view
    SET @CommonSearchQuery = '
    WHERE
        (@status = 0 OR (@status = 1 AND ProductPaginationView.IsActive = 1) OR (@status = 2 AND ProductPaginationView.IsActive != 1))
        AND (@groupId = 0 OR (@groupId = ProductPaginationView.Group_Id))
        AND (@categoryId = 0 OR (@categoryId = ProductPaginationView.CategoryId))
        AND (@isfavorite = 0 OR (@isfavorite = 1 AND ProductFavorite.ProductId > 0))
        AND (@supplierId = 0 OR (@supplierId = ProductPaginationView.ProductSupplierId AND @isMainSupplier = 1) OR (@supplierId IN (SELECT ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = ProductPaginationView.ProductId AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
        AND (@whatToShow = 0 OR (@whatToShow = 1 AND ProductPaginationView.IsPackage = 1) OR (@whatToShow = 2 AND ProductPaginationView.IsPackage != 1))
        AND (@isStockItem = 0 OR (@isStockItem = 1 AND ProductPaginationView.StockItem = 1))
        AND (@isForRent = 0 OR (@isForRent = 1 AND ProductPaginationView.IsForRent = 1))
        AND (@type IS NULL OR @type = '''' OR ProductPaginationView.Type = @type)
        AND (@hasReplacement = 0 OR (@hasReplacement = 1 AND @AlternativeNumbersEnabled = 1 AND CTE_HasReplacement.ProductId IS NOT NULL))
        AND (@isReplacement = 0 OR (@isReplacement = 1 AND @AlternativeNumbersEnabled = 1 AND CTE_IsReplacement.ProductId IS NOT NULL))
        AND (@hasAlternatives = 0 OR (@hasAlternatives = 1 AND @AlternativeNumbersEnabled = 1 AND CTE_HasAlternatives.ProductId IS NOT NULL))
        AND 
            (
            ProductPaginationView.Number LIKE ''%''+@search+''%''
            OR ProductPaginationView.Name LIKE ''%''+@search+''%''
            OR ProductPaginationView.ShortName LIKE ''%''+@search+''%''
            OR ProductPaginationView.ProductGroupName LIKE ''%''+@search+''%''
            OR ProductPaginationView.ProductGroupNumber LIKE ''%''+@search+''%''
            OR ProductPaginationView.ProductCategoryName LIKE ''%''+@search+''%''
            OR ProductPaginationView.Type LIKE ''%''+@search+''%''
            OR ProductPaginationView.CostPrice LIKE ''%''+@search+''%''
            OR ProductPaginationView.SalesPrice LIKE ''%''+@search+''%''
            OR ProductPaginationView.GrosMargin LIKE ''%''+@search+''%''
            OR ProductPaginationView.Barcode LIKE ''%''+@search+''%''
            OR CONVERT(VARCHAR(25), ProductPaginationView.PriceValidFrom, 126) LIKE ''%''+@search+''%''
            OR ProductPaginationView.AlternativeProductNumber_1 LIKE ''%''+@search+''%''
            OR ProductPaginationView.AlternativeProductNumber_2 LIKE ''%''+@search+''%''
            OR ProductPaginationView.SupplierArticleNumber LIKE ''%''+@search+''%''
            OR ProductPaginationView.SupplierName LIKE ''%''+@search+''%''
            OR ProductPaginationView.SupplierPrice LIKE ''%''+@search+''%''
            OR (@AlternativeNumbersEnabled = 1 AND CTE_AlternativeNumbersSearch.ProductId IS NOT NULL)
            )
    '

    -- QUERY TO RETURN RECORDS using ProductPaginationView
    SET @SqlQuery = @CTEQuery + '
        SELECT *
            FROM  ( SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
            SELECT ProductPaginationView.ProductId as Id,
                  ProductPaginationView.Number,
                  ProductPaginationView.Name,
                  ProductPaginationView.Description,
                  ProductPaginationView.ShortName,
                  ProductPaginationView.Type,
                  ProductPaginationView.Group_Id,
                  ProductPaginationView.CategoryId,
                  ProductPaginationView.UnitId,
                  ProductPaginationView.IsActive,
                  ProductPaginationView.StockItem,
                  ProductPaginationView.InventoryItem,
                  ProductPaginationView.CertificateRequired,
                  ProductPaginationView.HS,
                  ProductPaginationView.COO,
                  ProductPaginationView.CostPrice,
                  ProductPaginationView.GrosMargin,
                  ProductPaginationView.SalesPrice,
                  ProductPaginationView.PriceValidFrom,
                  ProductPaginationView.VATId,
                  ProductPaginationView.SalesAccountId,
                  ProductPaginationView.Available,
                  ProductPaginationView.MinStock,
                  ProductPaginationView.OrderQty,
                  ProductPaginationView.Length,
                  ProductPaginationView.Width,
                  ProductPaginationView.Thickness,
                  ProductPaginationView.Weight,
                  ProductPaginationView.Radius,
                  ProductPaginationView.Area,
                  ProductPaginationView.MinLength,
                  ProductPaginationView.MinWidth,
                  ProductPaginationView.MinThickness,
                  ProductPaginationView.MaxLength,
                  ProductPaginationView.MaxWidth,
                  ProductPaginationView.MaxThickness,
                  ProductPaginationView.SalesPriceIncVat,
                  ProductPaginationView.IsPackage,
                  ProductPaginationView.Image,
                  ProductPaginationView.SharePoint_Link,
                  ProductPaginationView.SharePoint_Id,
                  ProductPaginationView.BatchRequired,
                  ProductPaginationView.Barcode,
                  ProductPaginationView.ProductGroupName,
                  ProductPaginationView.ProductGroupNumber,
                  ProductPaginationView.ProductCategoryName,
                  ProductPaginationView.SaleUnitName,
                  ProductPaginationView.AlternativeProductNumber_1,
                  ProductPaginationView.AlternativeProductNumber_2,
                  ProductPaginationView.SupplierName,
                  ProductPaginationView.SupplierArticleNumber,
                  ProductPaginationView.SupplierPrice,
                  ProductPaginationView.ProductSupplierId,
                  ProductPaginationView.SalesAccountNumber,
                  ProductPaginationView.SalesAccountName,
                  ProductPaginationView.CostAccountId,
                  ProductPaginationView.CostAccountNumber,
                  ProductPaginationView.CostAccountName,
                  ProductFavorite.ProductId AS IsFavorite,
                  CASE 
                      WHEN @AlternativeNumbersEnabled = 1 AND CTE_HasAlternatives.HasAlts = 1 THEN 1
                      ELSE 0
                  END AS HasAlternatives,
                  0 AS Total
              FROM ProductPaginationView
              LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = ProductPaginationView.ProductId AND ProductFavorite.UserId = @userid
              LEFT JOIN CTE_HasReplacement ON CTE_HasReplacement.ProductId = ProductPaginationView.ProductId
              LEFT JOIN CTE_IsReplacement ON CTE_IsReplacement.ProductId = ProductPaginationView.ProductId
              LEFT JOIN CTE_HasAlternatives ON CTE_HasAlternatives.ProductId = ProductPaginationView.ProductId
              LEFT JOIN CTE_AlternativeNumbersSearch ON CTE_AlternativeNumbersSearch.ProductId = ProductPaginationView.ProductId
                ' + @CommonSearchQuery + '
                   -- Add additional fields as needed
            ) AS ProductsWithRowNumbers) AS ProductsWithRowNumbers_2
            WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
        '

    SET @SqlQuery = @SqlQuery + '; '
    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @groupId INT, @whatToShow INT, @supplierId INT, @isMainSupplier INT, @status INT, @isfavorite INT, @userid INT, @isStockItem INT, @isForRent INT, @type NVARCHAR(255), @hasReplacement INT, @isReplacement INT, @hasAlternatives INT, @AlternativeNumbersEnabled BIT, @categoryId INT',
                                        @offset, @limit, @search, @SortColumn, @sortOrder, @groupId, @whatToShow, @supplierId, @isMainSupplier, @status, @isfavorite, @userid, @isStockItem, @isForRent, @type, @hasReplacement, @isReplacement, @hasAlternatives, @AlternativeNumbersEnabled, @categoryId

    EXEC sp_recompile P_PaginateProductsWithView
END
