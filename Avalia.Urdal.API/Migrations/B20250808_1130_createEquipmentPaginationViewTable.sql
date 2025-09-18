-- Create ProductPaginationView table for improved product pagination performance
-- Similar to EquipmentPaginationView but for products

-- Drop the table if it already exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductPaginationView]') AND type in (N'U'))
BEGIN
    DROP TABLE [dbo].[ProductPaginationView];
END

-- Create the table
BEGIN
    CREATE TABLE [dbo].[ProductPaginationView](
        [ProductId] [int] NOT NULL,
        [Number] [varchar](100) NULL,
        [Name] [varchar](255) NULL,
        [ShortName] [varchar](255) NULL,
        [Description] [text] NULL,
        [Type] [varchar](50) NULL,
        [Group_Id] [int] NULL,
        [UnitId] [int] NULL,
        [IsActive] [bit] NULL,
        [StockItem] [bit] NULL,
        [InventoryItem] [bit] NULL,
        [CertificateRequired] [bit] NULL,
        [HS] [varchar](50) NULL,
        [COO] [varchar](50) NULL,
        [CostPrice] [decimal](18, 2) NULL,
        [GrosMargin] [decimal](18, 2) NULL,
        [SalesPrice] [decimal](18, 2) NULL,
        [PriceValidFrom] [datetime] NULL,
        [VATId] [int] NULL,
        [SalesAccountId] [int] NULL,
        [Available] [decimal](18, 2) NULL,
        [MinStock] [decimal](18, 2) NULL,
        [OrderQty] [decimal](18, 2) NULL,
        [Length] [decimal](18, 2) NULL,
        [Width] [decimal](18, 2) NULL,
        [Thickness] [decimal](18, 2) NULL,
        [Weight] [decimal](18, 2) NULL,
        [Radius] [decimal](18, 2) NULL,
        [Area] [decimal](18, 2) NULL,
        [MinLength] [decimal](18, 2) NULL,
        [MinWidth] [decimal](18, 2) NULL,
        [MinThickness] [decimal](18, 2) NULL,
        [MaxLength] [decimal](18, 2) NULL,
        [MaxWidth] [decimal](18, 2) NULL,
        [MaxThickness] [decimal](18, 2) NULL,
        [SalesPriceIncVat] [decimal](18, 2) NULL,
        [IsPackage] [bit] NULL,
        [Image] [varchar](255) NULL,
        [SharePoint_Link] [varchar](max) NULL,
        [SharePoint_Id] [varchar](100) NULL,
        [BatchRequired] [bit] NULL,
        [Barcode] [varchar](100) NULL,
        
        -- Related entity names for faster lookups
        [ProductGroupName] [varchar](255) NULL,
        [ProductGroupNumber] [varchar](100) NULL,
        [SaleUnitName] [varchar](100) NULL,
        [AlternativeProductNumber_1] [varchar](100) NULL,
        [AlternativeProductNumber_2] [varchar](100) NULL,
        [SupplierName] [varchar](255) NULL,
        [SupplierArticleNumber] [varchar](100) NULL,
        [SupplierPrice] [decimal](18, 2) NULL,
        [ProductSupplierId] [int] NULL,
        [SalesAccountNumber] [varchar](50) NULL,
        [SalesAccountName] [varchar](255) NULL,
        [CostAccountId] [int] NULL,
        [CostAccountNumber] [varchar](50) NULL,
        [CostAccountName] [varchar](255) NULL,
        [IsFavorite] [int] NULL,
        
        -- Metadata
        [CreatedAt] [datetime] NULL,
        [UpdatedAt] [datetime] NOT NULL DEFAULT GETDATE(),
        
        CONSTRAINT [PK_ProductPaginationView] PRIMARY KEY CLUSTERED ([ProductId] ASC)
    );
    
    -- Create indexes for commonly searched/sorted fields
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_Number] ON [dbo].[ProductPaginationView] ([Number]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_Name] ON [dbo].[ProductPaginationView] ([Name]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_IsActive] ON [dbo].[ProductPaginationView] ([IsActive]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_Group_Id] ON [dbo].[ProductPaginationView] ([Group_Id]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_IsPackage] ON [dbo].[ProductPaginationView] ([IsPackage]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_Barcode] ON [dbo].[ProductPaginationView] ([Barcode]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_ProductSupplierId] ON [dbo].[ProductPaginationView] ([ProductSupplierId]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_SalesPrice] ON [dbo].[ProductPaginationView] ([SalesPrice]);
    CREATE NONCLUSTERED INDEX [IX_ProductPaginationView_CostPrice] ON [dbo].[ProductPaginationView] ([CostPrice]);
END
