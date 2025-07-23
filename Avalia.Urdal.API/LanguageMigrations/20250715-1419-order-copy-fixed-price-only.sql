IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withFixedPriceLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'withFixedPriceLine', N'Fixed price lines', N'Fixed price lines', N'Fixed price lines', N'Fixed price lines')
END;