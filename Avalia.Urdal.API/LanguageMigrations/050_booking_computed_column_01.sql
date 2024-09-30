IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'customersbookedtotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'customersbookedtotal', N'Amount customers booked of total', N'Amount customers booked of total')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'customersbookedpercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'customersbookedpercentage', N'Amount of booked customers in percentage', N'Amount of booked customers in percentage')
END;