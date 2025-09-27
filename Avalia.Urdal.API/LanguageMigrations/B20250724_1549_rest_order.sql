
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'restOrderInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'restOrderInfo', N'Some products have not been picked. What would you like to do?', N'Ordre er ikke plukket ferdig. Hva vil du gjøre?', N'Some products have not been picked. What would you like to do?', N'Some products have not been picked. What would you like to do?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'withRest')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'withRest', N'Invoice with rest order', N'Faktura med restordre', N'Invoice with rest order', N'Invoice with rest order')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'withoutRest')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'withoutRest', N'Invoice without rest order', N'Faktura uten restordre', N'Invoice without rest order', N'Invoice without rest order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'restOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'restOrder', N'Restorder', N'Restordre', N'Restorder', N'Restorder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'restOrderFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'restOrderFor', N'Restorder for', N'Restordre for', N'Restorder for', N'Restorder for')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'restOrderInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'restOrderInfo', N'A rest order will contain all uninvoiced products and hours from this order', N'En restordre vil inneholde alle ufakturerte produkter og timer fra denne ordren', N'A rest order will contain all uninvoiced products and hours from this order', N'A rest order will contain all uninvoiced products and hours from this order')
END;