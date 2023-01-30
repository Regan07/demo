Alter table SharePointSetting
Add
	RefreshTokenValidFrom datetime

GO

Alter table SharePointSetting Drop column RefreshTokenExpiresAt