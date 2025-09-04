ALTER TABLE CommonSetting
      ADD EmailBounceNotificationType NVARCHAR(50) NULL,
            EmailBounceDefaultReceivers NVARCHAR(500) NULL

GO

UPDATE CommonSetting SET EmailBounceNotificationType = 'sender', EmailBounceDefaultReceivers = '' WHERE EmailBounceNotificationType IS NULL OR EmailBounceDefaultReceivers IS NULL