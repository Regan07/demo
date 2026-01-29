ALTER TABLE SystemConfiguration
	 Add FieldInOrderReferenceEhf VARCHAR(50) NULL DEFAULT 1;

GO

UPDATE SystemConfiguration
SET FieldInOrderReferenceEhf = CASE WHEN UseYourReferenceInOrderReferenceEhf = 1 THEN 'your_reference' ELSE 'default' END;