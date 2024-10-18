IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'sentConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'sentConfirmation', N'Sent order confirmation', N'Sent order confirmation', N'Sent order confirmation', N'Sent order confirmation')
END;