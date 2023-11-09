update [OfferStatusList] set [Name] = 'message.offerStatus.draft' where [Status] = 1
update [OfferStatusList] set [Name] = 'message.offerStatus.new' where [Status] = 2
update [OfferStatusList] set [Name] = 'message.offerStatus.sent' where [Status] = 3
update [OfferStatusList] set [Name] = 'message.offerStatus.accepted' where [Status] = 4
update [OfferStatusList] set [Name] = 'message.offerStatus.declined' where [Status] = 5
update [OfferStatusList] set [Name] = 'message.offerStatus.contactMe' where [Status] = 6