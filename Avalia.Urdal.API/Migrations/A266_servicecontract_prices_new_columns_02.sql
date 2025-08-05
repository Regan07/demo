Alter table [ServiceContractHourPricing]
	Add OriginalPrice decimal(18, 2);

GO

Alter table [ServiceContractFixedPriceAgreement]
	Add OriginalPrice decimal(18, 2);

GO

Alter table [ServiceContract]
	Add IndexStartDate date,
	StartIndex decimal(18, 2),
	CurrentIndex decimal(18, 2),
	ContractPercentage int

GO