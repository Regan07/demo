IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portal' AND [Key] = 'activateRestOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'portal', N'activateRestOrder', N'Activate rest order', N'Activate rest order', N'Activate rest order', N'Activate rest order')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portal' AND [Key] = 'restOrderTip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'portal', N'restOrderTip', N'During the invoice creation, if there exists uninvoiced rows on the order, a warning will be shown to create rest order.', N'During the invoice creation, if there exists uninvoiced rows on the order, a warning will be shown to create rest order.', N'During the invoice creation, if there exists uninvoiced rows on the order, a warning will be shown to create rest order.', N'During the invoice creation, if there exists uninvoiced rows on the order, a warning will be shown to create rest order.')
END;
