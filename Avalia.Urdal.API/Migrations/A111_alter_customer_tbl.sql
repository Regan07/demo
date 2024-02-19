ALTER TABLE Customer
	Add HasFixedPrice bit,
		IsHourlyBased bit;

GO

CREATE TABLE [dbo].[ProjectFixedPricing](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProjectId] [int] NOT NULL,
	[Type] [varchar](100) NULL,
	[ProductId] [int] NULL,
	[WorkTypeId] [int] NULL,
	[SalePrice] [decimal](18, 2) NULL,
 CONSTRAINT [PK_ProjectFixedPricing] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE Project
	Add HasFixedPrice bit,
		IsHourlyBased bit;

GO

ALTER TABLE DiscountGroup
	Add Margin decimal(18, 2);

GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, Order_No,Is_Setting_Page, Parent_Id)
		VALUES ('LEGACY: Product earnings', 'LEGACY: Product earnings', 'LEGACY: Product earnings', 'LEGACY: Product earnings', 1, '/legacy_product_earnings', 'mdi-percent-box-outline',
		47, 1, (Select TOP(1) Parent_Id From WebPage where Path = '/discountgroups'));
GO

Update WebPage set
NAME_EN = 'Product margin and discount'
,Name_NO = 'Product margin and discount'
,Name_PO = 'Product margin and discount'
,Name_SW = 'Product margin and discount'
where Path = '/discountgroups'

Go

ALTER TABLE Customer
	Add GlobalSettingForMarginAndDiscount bit;

GO