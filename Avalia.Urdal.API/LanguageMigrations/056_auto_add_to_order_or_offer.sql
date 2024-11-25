IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'autoAddToOfferOrOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'autoAddToOfferOrOrder', N'Auto add to offer/order', N'Auto add to offer/order', N'Auto add to offer/order', N'Auto add to offer/order')
END;