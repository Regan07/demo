IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'fieldForOrderReference')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'admin', N'fieldForOrderReference', N'Select field to use in OrderReference', N'Select field to use in OrderReference', N'Select field to use in OrderReference', N'Select field to use in OrderReference')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'fieldForOrderReference')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'portalinfo', N'fieldForOrderReference', N'Value to use in Stralfors OrderReference', N'Value to use in Stralfors OrderReference', N'Value to use in Stralfors OrderReference', N'Value to use in Stralfors OrderReference')
END;