IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'orderStartDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'orderStartDate', N'Order Start date', N'Order Start date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'totalOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'totalOrder', N'Total orders', N'Total orders')
END;