Alter table Appointment
add
	OutlookEventId varchar(255) -- adding this for doing upsert to prevent duplication issue when syncing from Outlook