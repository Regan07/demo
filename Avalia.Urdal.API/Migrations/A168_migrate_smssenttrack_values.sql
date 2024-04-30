 Update [SmsSentTrack]
	Set Body = JSON_VALUE([SmsSentTrack].SmsModel, '$.Body'),
	[Status] = JSON_VALUE([SmsSentTrack].SmsModel, '$.Status'),
	MessageId = JSON_VALUE([SmsSentTrack].SmsModel, '$.MessageId'),
	ScheduledAt = null,
	DateSent = null;

INSERT INTO [WebPage] (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
	VALUES('Sms sent history', 'Sms sent history','Sms sent history', 'Sms sent history', 1, '/sms_history', 'sms_history', 'mdi-message-text-clock', 24, 0, 0, 0, 'layout.smsHistory' )
GO