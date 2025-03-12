ALTER TABLE [Product]
	DROP COLUMN ShopifyMetaFieldsData;

GO

DROP TABLE ShopifyCustomField;

GO

ALTER TABLE [Product]
	ADD IsActiveOnShopify bit;

GO

UPDATE [Product] SET IsActiveOnShopify = IsActive;