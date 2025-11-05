IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'forNewOrderSetTypeTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'forNewOrderSetTypeTo', N'For new orders set type to', N'For nye ordre set type til', N'For new orders set type to', N'For new orders set type to')
END;