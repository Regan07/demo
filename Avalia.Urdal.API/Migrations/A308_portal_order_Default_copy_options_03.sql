ALTER TABLE SystemConfiguration
	 Add OrderCopyOptionSetCost bit NULL;

GO

UPDATE SystemConfiguration
	SET OrderCopyOptionSetCost = 1;