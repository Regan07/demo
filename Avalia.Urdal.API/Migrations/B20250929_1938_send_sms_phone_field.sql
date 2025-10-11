ALTER TABLE SystemConfiguration
	 Add ShowSendSMSToAllPhoneField bit NULL;

GO

UPDATE SystemConfiguration SET ShowSendSMSToAllPhoneField = 1;