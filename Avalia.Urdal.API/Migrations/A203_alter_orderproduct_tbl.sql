ALTER TABLE OrderProduct
	ADD [ZoneValue] [varchar](50) NULL,
		[Unit_Id] int NULL,
		[SaleAccountId] int NULL,
		[CostAccountId] int NULL;

GO

ALTER TABLE OfferProduct
	ADD 
		[Number] varchar(255) NULL,
		[ZoneValue] [varchar](50) NULL,
		[Unit_Id] int NULL;