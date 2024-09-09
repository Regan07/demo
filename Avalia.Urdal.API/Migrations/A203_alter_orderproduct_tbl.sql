ALTER TABLE OrderProduct
	ADD [ZoneValue] [varchar](50) NULL,
		[KickBack] [decimal](18, 2) NULL,
		[Unit_Id] int NULL,
		[SaleAccountId] int NULL,
		[CostAccountId] int NULL;