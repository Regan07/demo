IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'havingUnpaidInvoices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'customer', N'havingUnpaidInvoices', N'Customer have unpaid and dued invoice', N'Kunde har ubetalt og forfalt faktura', N'Customer have unpaid and dued invoice', N'Customer have unpaid and dued invoice')
END;
