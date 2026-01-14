
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'offerNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'offerNotification', N'Offer notification', N'Offer notification', N'Offer notification', N'Offer notification')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderOfferPdfDownloadDefaultSelection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'orderOfferPdfDownloadDefaultSelection', N'Order/Offer pdf default selection', N'Order/Offer pdf default selection', N'Order/Offer pdf default selection', N'Order/Offer pdf default selection')
END;
