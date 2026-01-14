ALTER TABLE SystemConfiguration
	 Add OrderCopyOptionProduct bit NULL,
	 OrderCopyOptionDocument bit NULL,
	 OrderCopyOptionImage bit NULL,
	 OrderCopyOptionEquipment bit NULL,
	 OrderCopyOptionFacilityAddress bit NULL,
	 OrderCopyOptionChecklist bit NULL;

GO

UPDATE SystemConfiguration
	SET OrderCopyOptionProduct = 1,
		OrderCopyOptionDocument = 1,
		OrderCopyOptionImage = 1,
		OrderCopyOptionEquipment = 1,
		OrderCopyOptionFacilityAddress = 1,
		OrderCopyOptionChecklist = 1;