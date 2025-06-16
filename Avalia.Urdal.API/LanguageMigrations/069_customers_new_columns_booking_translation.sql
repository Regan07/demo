IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'lastinvoicedate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'lastinvoicedate',
        N'Last invoice date',
        N'Last invoice date',
        N'Last invoice date',
        N'Last invoice date'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'lastservicedate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'lastservicedate',
        N'Last service date',
        N'Last service date',
        N'Last service date',
        N'Last service date'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'nextservicedate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'nextservicedate',
        N'Next service date',
        N'Next service date',
        N'Next service date',
        N'Next service date'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'bookingstatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'bookingstatus',
        N'Booking status',
        N'Booking status',
        N'Booking status',
        N'Booking status'
    )
END