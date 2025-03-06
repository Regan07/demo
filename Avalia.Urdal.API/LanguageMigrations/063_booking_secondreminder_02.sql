IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'updatesalespricetitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'updatesalespricetitle',
        N'Update sales price for servicecontracts',
        N'Oppdater salgspriser for serviceavtaler',
        N'Update sales price for servicecontracts',
        N'Update sales price for servicecontracts'
    )
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'notifyBy2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'notifyBy2', N'Notify by (2nd reminder)', N'Notify by (2nd reminder)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'recordhavebooking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'recordhavebooking',
        N'This record currently has an active booking. Changing the address will cancel the booking for this record. Do you want to proceed?',
        N'This record currently has an active booking. Changing the address will cancel the booking for this record. Do you want to proceed?',
        N'This record currently has an active booking. Changing the address will cancel the booking for this record. Do you want to proceed?',
        N'This record currently has an active booking. Changing the address will cancel the booking for this record. Do you want to proceed?'
    )
END;