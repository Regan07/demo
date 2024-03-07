IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'elements')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
     VALUES (N'production', N'elements', N'Elements', N'Elementer', N'Elements', N'Elements')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Elementer' where [SectionKey] = 'production' AND [Key] = 'elements'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'checklistSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
     VALUES (N'settings', N'checklistSettings',
    N'Checklist setting',
    N'Sjekkliste innstillinger',
    N'Checklist setting',
    N'Checklist setting'
)
END
    UPDATE [dbo].[Translation] 
     SET [No_Value] = 'Sjekkliste innstillinger' where [SectionKey] = 'settings' AND [Key] = 'checklistSettings'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customerSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'customer', N'customerSign', N'Customer signature', N'Kundesignatur',  N'Customer signature', N'Customer signature')
END
    UPDATE [dbo].[Translation]
     SET [No_Value] = 'Kundesignatur' where [SectionKey] = 'customer' AND [Key] = 'customerSign'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'responsibleSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
     VALUES (N'common', N'responsibleSign', N'Signatur ansvarlig', N'Responsible signature',  N'Responsible signature', N'Responsible signature')
END 
    UPDATE [dbo].[Translation] 
     SET [No_Value] = 'Signatur ansvarlig' where [SectionKey] = 'common' AND [Key] = 'responsibleSign'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'inspectorSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
     VALUES (N'common', N'inspectorSign', N'Inspector signature', N'Signatur kontrollør',  N'Inspector signature', N'Inspector signature')
END
    UPDATE [dbo].[Translation] 
     SET [No_Value] = 'Signatur kontrollør' where [SectionKey] = 'common' AND [Key] = 'inspectorSign'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'footerDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'footerDescription',
    N'Footer description',
    N'Bunntekst',
    N'Footer description',
    N'Footer description'
)
END
    UPDATE [dbo].[Translation] 
     SET [No_Value] = 'Bunntekst' where [SectionKey] = 'checklist' AND [Key] = 'footerDescription'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'viewMap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
     VALUES (N'equipment', N'viewMap', N'View map', N'Vis kart', N'View map', N'View map')
END
    UPDATE [dbo].[Translation] 
     SET [No_Value] = 'Vis kart' where [SectionKey] = 'equipment' AND [Key] = 'viewMap'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'accept')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
     VALUES (N'equipment', N'accept', N'Accept', N'Bekreft', N'Accept', N'Accept')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Bekreft' where [SectionKey] = 'equipment' AND [Key] = 'accept'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'letMeAttend')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
     VALUES (N'equipment', N'letMeAttend', N'Let me attend', N'La meg delta', N'Let me attend', N'Let me attend')
END
    UPDATE [dbo].[Translation] 
     SET [No_Value] = 'La meg delta' where [SectionKey] = 'equipment' AND [Key] = 'letMeAttend'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'assignto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'equipment', N'assignto', N'Assign to', N'Tildel til', N'Assign to', N'Assign to')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Tildel til' where [SectionKey] = 'equipment' AND [Key] = 'assignto'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'assign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'equipment', N'assign', N'Assign', N'Tildel', N'Assign', N'Assign')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Tildel' where [SectionKey] = 'equipment' AND [Key] = 'assign'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'productCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'order', N'productCost', N'Product cost', N'Produktkost', N'Product cost', N'Product cost')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Produktkost' where [SectionKey] = 'order' AND [Key] = 'productCost'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'hourCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'order', N'hourCost', N'Hour cost', N'Timekost', N'Hour cost', N'Hour cost')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Timekost' where [SectionKey] = 'order' AND [Key] = 'hourCost'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'circleno')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'circleno', N'Circle no', N'Kretsnr',  N'Circle no', N'Circle no')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Kretsnr' where [SectionKey] = 'equipment' AND [Key] = 'circleno'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'refrigerantCircle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'refrigerantCircle', N'Refrigerant circle', N'Kuldemediekrets',  N'Refrigerant circle', N'Refrigerant circle')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Kuldemediekrets' where [SectionKey] = 'equipment' AND [Key] = 'refrigerantCircle'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'totalCo2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'totalCo2', N'Total Co2', N'Totalt Co2',  N'Total Co2', N'Total Co2')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Totalt Co2' where [SectionKey] = 'equipment' AND [Key] = 'totalCo2'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'numberOfCircles')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'numberOfCircles', N'Number of circles', N'Antall kretser',  N'Number of circles', N'Number of circles')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Antall kretser' where [SectionKey] = 'equipment' AND [Key] = 'numberOfCircles'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'privateCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'privateCustomer',
    N'Private customer',
    N'Privat',
    N'Private customer',
    N'Private customer'
)
END
   UPDATE [dbo].[Translation] SET [No_Value] = 'Privat' where [SectionKey] = 'customer' AND [Key] = 'privateCustomer'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'enterpriseCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'enterpriseCustomer',
    N'Enterprise customer',
    N'Bedrift',
    N'Enterprise customer',
    N'Enterprise customer'
)
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Bedrift' where [SectionKey] = 'customer' AND [Key] = 'enterpriseCustomer'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'partialCreditOrders', N'Partial credit orders', N'Delkrediteringer', N'Partial credit orders', N'Partial credit orders')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Delkrediteringer' where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrders'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrdersCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'partialCreditOrdersCount', N'No. of partial credit orders', N'Antall delkrediteringer', N'No. of partial credit orders', N'No. of partial credit orders')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Antall delkrediteringer' where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrdersCount'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'parentInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'parentInvoice', N'Parent invoice', N'Hovedfaktura', N'Parent invoice', N'Parent invoice')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Hovedfaktura' where [SectionKey] = 'invoice' AND [Key] = 'parentInvoice'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'selectStandard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'reports', N'selectStandard', N'Select standard', N'Velg standard', N'Select standard', N'Select standard')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Velg standard' where [SectionKey] = 'reports' AND [Key] = 'selectStandard'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'atOrderCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'notification', N'atOrderCreation', N'At order creation', N'Ved ordre opprettelse', N'At order creation', N'At order creation')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Ved ordre opprettelse' where [SectionKey] = 'notification' AND [Key] = 'atOrderCreation'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'userViewing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'equipment', N'userViewing', N'{number} users viewing this page', N'{number}  brukere ser på', N'{number} users viewing this page', N'{number} users viewing this page')
END
    UPDATE [dbo].[Translation] SET [No_Value] = '{number} brukere ser på' where [SectionKey] = 'equipment' AND [Key] = 'userViewing'
