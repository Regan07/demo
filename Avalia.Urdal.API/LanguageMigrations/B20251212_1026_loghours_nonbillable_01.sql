IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'timer' AND [Key] = 'noninvoiceable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'timer', N'noninvoiceable',
        N'Non invoiceable work',
        N'Non invoiceable work',
        N'Non invoiceable work',
        N'Non invoiceable work')
END;