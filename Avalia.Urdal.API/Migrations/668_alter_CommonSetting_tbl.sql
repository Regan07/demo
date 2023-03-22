Alter table [CommonSetting]
	Add OrganizationNumberPostFix varchar(max)
Go

Update [CommonSetting]
Set OrganizationNumberPostFix='MVA'
Go