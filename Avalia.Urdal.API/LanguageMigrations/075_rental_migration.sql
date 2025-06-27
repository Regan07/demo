IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'creationOfInvoicesForFollowingOrdersHaveFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'rental', N'creationOfInvoicesForFollowingOrdersHaveFailed', N'Creation of invoices for following orders have failed and support is notified.', N'Opprettelse av fakturaer feilet for følgende ordre. Support er varslet.')
END;