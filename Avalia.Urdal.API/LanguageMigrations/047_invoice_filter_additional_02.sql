IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'typeFilter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'typeFilter', N'Invoice type filter', N'Invoice type filter')
END;
GO
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'destributionStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'destributionStatus', N'Destribution status', N'Destribution status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'open')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'smtp2GoStatus', N'open', N'Open', N'Open')
END;
UPDATE [dbo].[Translation] SET [No_Value] = N'Faktura sent som' WHERE [SectionKey] = 'invoice' AND [Key] = 'typeFilter';
UPDATE [dbo].[Translation] SET [En_Value] = N'Distribution status', [No_Value] = N'Forsendelsestatus' WHERE [SectionKey] = 'invoice' AND [Key] = 'destributionStatus';