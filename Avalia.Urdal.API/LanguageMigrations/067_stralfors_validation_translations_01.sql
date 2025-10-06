IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'ehfNotAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'ehfNotAvailable',
        N'EHF is not available for this organisation',
        N'EHF er ikke tilgjengelig for dette selskapet',
        N'EHF is not available for this organisation',
        N'EHF is not available for this organisation'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errValidEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errValidEmail',
        N'Email is not registered. We will try to send the eFaktura and use postal service as backup.',
        N'Epost er ikke registrert. Prøver å sende som eFaktura og bruker brev som alternativ kanal.',
        N'Email is not registered. We will try to send the eFaktura and use postal service as backup.',
        N'Email is not registered. We will try to send the eFaktura and use postal service as backup.'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errInvalidEmailFormat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errInvalidEmailFormat',
        N'Invalid email format',
        N'Invalid email format',
        N'Invalid email format',
        N'Invalid email format'
    )
END
