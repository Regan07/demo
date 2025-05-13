CREATE TABLE [dbo].[ShopifyProductVariant](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SourceProductId] int,
	[VariantLabel] varchar(255),
	[ProductId] int,
	[VariantId] bigint,
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int
 CONSTRAINT [PK_ShopifyProductVariant] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO