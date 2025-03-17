ALTER TABLE ServiceContractSettings
	 Add OrderDateToShow int NULL

GO

UPDATE ServiceContractSettings SET OrderDateToShow = 2