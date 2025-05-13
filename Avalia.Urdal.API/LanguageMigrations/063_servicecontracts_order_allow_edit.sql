IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'addresschangedprompt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'addresschangedprompt',
        N'All {module} related to this service contract will be updated with new address. Would you like to proceed?',
        N'All {module} related to this service contract will be updated with new address. Would you like to proceed?',
        N'All {module} related to this service contract will be updated with new address. Would you like to proceed?',
        N'All {module} related to this service contract will be updated with new address. Would you like to proceed?'
    )
END