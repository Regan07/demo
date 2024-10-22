IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'useOfferSenderSystemEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'useOfferSenderSystemEmail', N'Set system email as default for offer sending', N'Set system email as default for offer sending', N'Set system email as default for offer sending', N'Set system email as default for offer sending')
END;