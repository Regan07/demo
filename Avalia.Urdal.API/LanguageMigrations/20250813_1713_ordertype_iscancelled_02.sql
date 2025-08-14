IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'isCancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'common', N'isCancelled', N'Is cancelled', N'Is cancelled', N'Is cancelled', N'Is cancelled')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'isRemovedFromOrderList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'common', N'isRemovedFromOrderList', N'Removed from order list', N'Removed from order list', N'Removed from order list', N'Removed from order list')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatus' AND [Key] = 'cancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatus', N'cancelled', N'Cancelled', N'Kansellert', N'Cancelled', N'Cancelled')
END;
