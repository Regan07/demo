IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'includediscountinstralfors')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'includediscountinstralfors', N'Include discount in Stralfors payload', N'Include discount in Stralfors payload', N'Include discount in Stralfors payload', N'Include discount in Stralfors payload')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portalinfo' AND [Key] = 'includediscountinstralfors')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'portalinfo', N'includediscountinstralfors', N'Include invoice line item discount when submitting data to Stralfors', N'Include invoice line item discount when submitting data to Stralfors', N'Include invoice line item discount when submitting data to Stralfors', N'Include invoice line item discount when submitting data to Stralfors')
END;
