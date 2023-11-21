ALTER TABLE SystemConfiguration
	 Add ShowFaciltiesAddress bit NOT NULL DEFAULT(1);

GO

--update default value
UPDATE SystemConfiguration
SET ShowFaciltiesAddress = 1
  WHERE HasEquipmentAndFacilityAddress = 1;