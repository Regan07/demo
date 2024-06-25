IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'dosyncdimension')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'dosyncdimension', N'Sync Dimension', N'Sync Dimension')
END;
GO
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'dimensionordinal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'dimensionordinal', N'Dimension Ordinal(1/2/3)', N'Dimension Ordinal(1/2/3)')
END;