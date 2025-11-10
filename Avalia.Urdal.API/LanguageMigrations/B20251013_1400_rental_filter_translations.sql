-- Months translations
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'availabileOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'rental', N'availabileOn', N'Available on', N'Available on', N'Available on', N'Available on')
END;
