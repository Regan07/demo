IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUserTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUserTitle',
    N'Number of calls per user per period',
    N'Antall telefoner per bruker for en periode',
    N'Number of calls per user per period',
    N'Number of calls per user per period'
)
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUserAndStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUserAndStatus',
    N'Leads call chart per user and status',
    N'Leads telefoner per bruker og status',
    N'Leads call chart per user and status',
    N'Leads call chart per user and status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUserAndStatusTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUserAndStatusTitle',
    N'Number of calls per user and status',
    N'Antall telefoner per bruker og status',
    N'Number of calls per user and status',
    N'Number of calls per user and status'
)
END;