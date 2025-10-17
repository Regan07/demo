ALTER TABLE SmsSetting
ADD MailBody NVARCHAR(MAX) NULL;
GO

-- Initialize MailBody with existing SmsContent values
UPDATE SmsSetting SET MailBody = SmsContent;
GO