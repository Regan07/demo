IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'creationOfInvoicesForFollowingOrdersHaveFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'rental', N'creationOfInvoicesForFollowingOrdersHaveFailed', N'Creation of invoices for following orders have failed and support is notified.', N'Automatisk opprettelse av fakturaer feilet og support er varslet. Gjelder ordre:')
END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'Creation of invoices for following orders have failed and support is notified.', 
        [No_Value] = 'Automatisk opprettelse av fakturaer feilet og support er varslet. Gjelder ordre:'
        WHERE [SectionKey] = 'rental' AND [Key] = 'creationOfInvoicesForFollowingOrdersHaveFailed';   
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'currencychangeonoverviewmsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'rental', N'currencychangeonoverviewmsg', N'To change currency to go overview page', N'To change currency to go overview page')
END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'To change currency to go overview page', 
        [No_Value] = 'To change currency to go overview page'
        WHERE [SectionKey] = 'rental' AND [Key] = 'currencychangeonoverviewmsg';   
GO