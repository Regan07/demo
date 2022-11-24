Alter table [SharePointCredential]
Add [AccessToken] varchar(100),
	[PWAAccessToken] varchar(100),
	[PWARefreshToken] varchar(100),
	[AccessTokenExpiresAt] DateTime,
	[PWAAccessTokenExpiresAt] DateTime,
	[RefreshToken] varchar(100);

Alter table [SharePointSetting]
Add [AccessToken] varchar(100),
	[SiteId] varchar(100);