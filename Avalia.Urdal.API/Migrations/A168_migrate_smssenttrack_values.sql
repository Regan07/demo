 Update [SmsSentTrack]
	Set Body = JSON_VALUE([SmsSentTrack].SmsModel, '$.Body'),
	[Status] = JSON_VALUE([SmsSentTrack].SmsModel, '$.Status'),
	MessageId = JSON_VALUE([SmsSentTrack].SmsModel, '$.MessageId'),
	ScheduledAt = null,
	DateSent = null