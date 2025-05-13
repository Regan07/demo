IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'deleteequipmentconfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'deleteequipmentconfirmation',
        N'Would you like to remove the equipment from contract?',
        N'Vil du fjerne anlegget fra kontrakten?',
        N'Would you like to remove the equipment from contract?',
        N'Would you like to remove the equipment from contract?'
    )
END

GO
