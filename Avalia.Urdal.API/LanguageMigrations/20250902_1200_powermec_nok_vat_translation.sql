-- Translation for NOK VAT display in Powermec invoice template
-- Task: #26917 - Add NOK VAT display functionality

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'mvaInNok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'invoicePdf', N'mvaInNok', N'VAT in NOK', N'MVA i NOK', N'VAT in NOK', N'MVA i NOK')
END;
