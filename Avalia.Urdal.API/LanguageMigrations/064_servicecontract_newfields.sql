IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'orderdescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'orderdescription',
        N'Description (for order description)',
        N'Beskrivelse (til ordre beskrivelse)',
        N'Description (for order description)',
        N'Description (for order description)'
    )
END

GO