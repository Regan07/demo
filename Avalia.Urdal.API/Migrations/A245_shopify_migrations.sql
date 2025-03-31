CREATE TABLE [dbo].[ShopifyCollection](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] varchar(255),
	[IsPublished] bit,
	PublishedAt datetime,
	ImagePath varchar(1000),
	ShopifyId bigint
 CONSTRAINT [PK_ShopifyCollection] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ShopifyCustomField](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Module] varchar(50),
	[Key] varchar(250),
	[Name] varchar(250),
	[Ref] varchar(250),
	[Type] varchar(250),
	[Validations] varchar(max),
	[SortOrder] int
 CONSTRAINT [PK_ShopifyCustomField] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ContactAddressRelation](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NOT NULL,
	[ContactId] [int] NOT NULL,
	[CustomerAddressId] [int] NOT NULL,
	IntegrationErrorMessage varchar(max),
	ShopifyId bigint
 CONSTRAINT [PK_ContactAddressRelation] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE Contact
	ADD ShopifyId bigint,
		IntegrationErrorMessage varchar(max);

GO

ALTER TABLE Customer
	ADD ShopifyId bigint,
		[Location] varchar(50),
		PrivateContactId int;

GO

ALTER TABLE CustomerAddress
ADD
	ShopifyId bigint,
	IntegrationErrorMessage varchar(max);

GO

ALTER TABLE Product
ADD
	ShopifyId bigint,
	ShopifyVarientId bigint,
	ShopifyCollectionIds varchar(50),
	IntegrationErrorMessage varchar(max),
	ShopifyMetaFieldsData varchar(max);

GO

ALTER TABLE  [Order]
ADD
	ShopifyId bigint,
	ShopifyOrderName varchar(200),
	ShopifyShippingMethod varchar(50);

GO

ALTER TABLE [OrderProduct]
ADD
	ShopifyId bigint

GO

ALTER TABLE [OrderOverview]
ADD
	ShopifyId bigint,
	ShopifyFulFillmentOrderId bigint,
	ShopifyFulfillmentOrderLineItemId bigint;

GO

ALTER TABLE PackingList
ADD
	TrackingNumber varchar(250),
	ShopifyFulfilmentOrderId bigint;

GO

CREATE TABLE [dbo].[ShopifyConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ShopUrl] varchar(255),
	[AccessToken] varchar(max)
 CONSTRAINT [PK_ShopifyConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ShopifyProductImage](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[ShopifyId] bigint,
	[SharePointId] varchar(100),
	[IsMainThumbnail] [bit],
	[SyncToShoppify] bit
 CONSTRAINT [PK_ShopifyProductImage] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Shopify collections', N'Shopify collections', N'Shopify collections', N'Shopify collections', 0, N'shopifycollections', '/shopify_collections' ,N'mdi-shopping-outline', (Select (Order_No) From WebPage where Path = '/product_units'), 0, (Select (Parent_Id) From WebPage where Path = '/product_units'), 1, 'layout.shopify')
GO