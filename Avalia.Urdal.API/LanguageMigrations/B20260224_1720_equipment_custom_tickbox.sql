IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'customTickbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'customTickbox', N'Custom tickbox', N'Custom tickbo', N'Custom tickbox', N'Custom tickbox')
END;
