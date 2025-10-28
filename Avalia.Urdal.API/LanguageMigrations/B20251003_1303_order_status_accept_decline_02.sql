IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'setOrderStatusOnAccept')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'common', N'setOrderStatusOnAccept', N'Set on accept', N'Set on accept', N'Set on accept', N'Set on accept')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'setOrderStatusOnDecline')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'common', N'setOrderStatusOnDecline', N'Set when not accepted', N'Set when not accepted', N'Set when not accepted', N'Set when not accepted')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'setOrderStatusOnAccept')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'setOrderStatusOnAccept', N'Set to this order status if accepted', N'Set to this order status if accepted', N'Set to this order status if accepted', N'Set to this order status if accepted')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'setOrderStatusOnDecline')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'setOrderStatusOnDecline', N'Set to this order status if not accepted', N'Set to this order status if not accepted', N'Set to this order status if not accepted', N'Set to this order status if not accepted')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'orderNotification', N'Order notification', N'Order notification', N'Order notification', N'Order notification')
END;