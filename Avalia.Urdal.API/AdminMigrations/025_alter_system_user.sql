Alter table SystemUser
	Add GraphWebHookRenewAt DATETIME null
Go


ALTER TABLE [dbo].[GraphSubscription] 
ALTER COLUMN [ExpiresAt] DATETIMEOFFSET NULL;

GO

UPDATE [dbo].[GraphSubscription] 
SET [ExpiresAt] = TODATETIMEOFFSET([ExpiresAt], '+00:00');