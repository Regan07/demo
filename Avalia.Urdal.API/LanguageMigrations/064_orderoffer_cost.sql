IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'costCol')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'costCol',
        N'Cost',
        N'Kostnad',
        N'Cost',
        N'Cost'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'invoicedCostCol')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'invoicedCostCol',
        N'Invoiced cost',
        N'Fakturert kostnad',
        N'Invoiced cost',
        N'Invoiced cost'
    )
END

GO