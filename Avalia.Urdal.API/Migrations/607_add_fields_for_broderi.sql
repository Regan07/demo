GO

Alter table [Product]
Add
	CategoryId int,
	Drawing varchar(255),
	IsProduction bit,
	Shopbox_Id int,
	Opencart_Id int,
	SyncToShopbox bit,
	SyncToOpencart bit,
	LastModifiedFromOC datetime,
	LastModifiedFromSB datetime,
	ExtendedProperties varchar(MAX),
	Color varchar(50);

GO

Alter table [Warehouse]
Add
	SyncToShopboxAndOpencart bit;


GO

Alter table [Customer]
Add
	Shopbox_Id int,
	Opencart_Id int,
	Want_Newsoffer_Mail bit;

GO

Alter table [ProductTax]
Add
	Shopbox_Id int;


GO

CREATE TABLE [dbo].[ProductCategory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NOT NULL,
	[Position] [int] NULL,
	[Shopbox_Id] [int] NULL,
	[Opencart_Id] [int] NULL,
	[IdRef] [varchar](max) NULL,
 CONSTRAINT [PK_ProductCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

CREATE TABLE [dbo].[OpencartConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BaseUrl] [varchar](255) NULL,
	[ApiToken] [varchar](max) NULL,
	[LastSyncedFromOC] [datetime] NULL,
	[LastSyncedOrdersAt] [datetime] NULL,
	[Modified_At] [datetime] NULL,
 CONSTRAINT [PK_OpencartConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

CREATE TABLE [dbo].[ShopboxConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BaseUrl] [varchar](max) NOT NULL,
	[AccessToken] [varchar](max) NOT NULL,
	[Client] [int] NOT NULL,
	[Branch] [int] NOT NULL,
	[LastSyncBasketsAt] [datetime] NULL,
	[StockReportCheckedAt] [datetime] NULL,
	[Modified_At] [datetime] NULL,
 CONSTRAINT [PK_ShopboxConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO