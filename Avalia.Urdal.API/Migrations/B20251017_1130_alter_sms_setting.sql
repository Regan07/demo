ALTER TABLE SmsSetting
ADD MailBody NVARCHAR(MAX) NULL;
GO

-- Initialize MailBody with existing SmsContent values
UPDATE SmsSetting SET MailBody = SmsContent;
GO


UPDATE SmsSetting
SET MailBody = REPLACE(REPLACE(MailBody, CHAR(13) + CHAR(10), '<br>'), CHAR(10), '<br>');

GO