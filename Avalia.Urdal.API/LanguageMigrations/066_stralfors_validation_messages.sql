IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerAddress',
        N'EHF: Customer address must not be empty',
        N'EHF: Customer address must not be empty',
        N'EHF: Customer address must not be empty',
        N'EHF: Customer address must not be empty'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerCity')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerCity',
        N'EHF: Customer city must not be empty',
        N'EHF: Customer city must not be empty',
        N'EHF: Customer city must not be empty',
        N'EHF: Customer city must not be empty'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerZip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerZip',
        N'EHF: Customer zip must not be empty',
        N'EHF: Customer zip must not be empty',
        N'EHF: Customer zip must not be empty',
        N'EHF: Customer zip must not be empty'
    )
END