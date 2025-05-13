IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'copytooltip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'copytooltip', N'Create a copy of the contract with the same price structure', N'Opprett en kopi av serviceavtale med samme prisstruktur', N'Create a copy of the contract with the same price structure', N'Create a copy of the contract with the same price structure')
END