IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'protocol' AND [Key] = 'mengdeg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'protocol', N'mengdeg', N'Mengede (gram)', N'Mengede (gram)', N'Mengede (gram)', N'Mengede (gram)')
END;