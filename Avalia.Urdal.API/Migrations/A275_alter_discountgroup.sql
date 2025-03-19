ALTER TABLE Contact
	ADD ShopifyCompanyContactId bigint,
		ShopifyCompanyContactErrorMessage varchar(max);

GO

ALTER TABLE CustomerPriority
	ADD ShopifyPriceListId bigint,
		PriceListErrorMessage varchar(max),
		ShopifyCatalogId bigint,
		CatalogErrorMessage varchar(max),
		ShopifyPublicationId bigint,
		PublicationErrorMessage varchar(max);