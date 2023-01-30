Alter table Tenant
Add
	AllowAllUserUnderOrganizationToLogin bit

GO

Update Tenant Set AllowAllUserUnderOrganizationToLogin = 1