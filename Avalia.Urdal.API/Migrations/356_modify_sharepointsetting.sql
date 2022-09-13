Alter table SharePointSetting
Add
	AccessTokenExpiresAt datetime,
	RefreshToken varchar(max),
	RefreshTokenExpiresAt datetime,
	UserDisplayName varchar(255)