--Remove HaveOutlookEventSync field from SystemConfiguration
Alter table SystemConfiguration
	Drop column HaveOutlookEventSync
	