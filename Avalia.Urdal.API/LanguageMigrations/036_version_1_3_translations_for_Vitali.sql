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
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'assignto', N'Assign to', N'Assign to', N'Assign to', N'Assign to')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Assign to' where [SectionKey] = 'equipment' AND [Key] = 'assignto'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'assign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'assign', N'Assign', N'Assign', N'Assign', N'Assign')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Assign' where [SectionKey] = 'equipment' AND [Key] = 'assign'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'productCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'productCost', N'Product cost', N'Product cost', N'Product cost', N'Product cost')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Product cost' where [SectionKey] = 'order' AND [Key] = 'productCost'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'hourCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'hourCost', N'Hour cost', N'Hour cost', N'Hour cost', N'Hour cost')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Hour cost' where [SectionKey] = 'order' AND [Key] = 'hourCost'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'circleno')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'circleno', N'Circle no', N'Circle no',  N'Circle no', N'Circle no')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Circle no' where [SectionKey] = 'equipment' AND [Key] = 'circleno'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'refrigerantCircle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'refrigerantCircle', N'Refrigerant circle', N'Refrigerant circle',  N'Refrigerant circle', N'Refrigerant circle')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Refrigerant circle' where [SectionKey] = 'equipment' AND [Key] = 'refrigerantCircle'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'totalCo2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'totalCo2', N'Total Co2', N'Total Co2',  N'Total Co2', N'Total Co2')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Total Co2' where [SectionKey] = 'equipment' AND [Key] = 'totalCo2'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'numberOfCircles')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'numberOfCircles', N'Number of circles', N'Number of circles',  N'Number of circles', N'Number of circles')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Number of circles' where [SectionKey] = 'equipment' AND [Key] = 'numberOfCircles'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'privateCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'privateCustomer',
    N'Private customer',
    N'Private customer',
    N'Private customer',
    N'Private customer'
)
END
   UPDATE [dbo].[Translation] SET [No_Value] = 'Private customer' where [SectionKey] = 'customer' AND [Key] = 'privateCustomer'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'enterpriseCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'enterpriseCustomer',
    N'Enterprise customer',
    N'Enterprise customer',
    N'Enterprise customer',
    N'Enterprise customer'
)
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Enterprise customer' where [SectionKey] = 'customer' AND [Key] = 'enterpriseCustomer'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'partialCreditOrders', N'Partial credit orders', N'Partial credit orders', N'Partial credit orders', N'Partial credit orders')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Partial credit orders' where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrders'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrdersCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'partialCreditOrdersCount', N'No. of partial credit orders', N'No. of partial credit orders', N'No. of partial credit orders', N'No. of partial credit orders')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'No. of partial credit orders' where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrdersCount'


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'parentInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'parentInvoice', N'Parent invoice', N'Parent invoice', N'Parent invoice', N'Parent invoice')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Parent invoice' where [SectionKey] = 'invoice' AND [Key] = 'parentInvoice'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'selectStandard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'selectStandard', N'Select standard', N'Select standard', N'Select standard', N'Select standard')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Select standard' where [SectionKey] = 'reports' AND [Key] = 'selectStandard'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'atOrderCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'atOrderCreation', N'At order creation', N'At order creation', N'At order creation', N'At order creation')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'At order creation' where [SectionKey] = 'notification' AND [Key] = 'atOrderCreation'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'userViewing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'userViewing', N'{number} users viewing this page', N'{number} users viewing this page', N'{number} users viewing this page', N'{number} users viewing this page')
END
    UPDATE [dbo].[Translation] SET [No_Value] = '{number} users viewing this page' where [SectionKey] = 'equipment' AND [Key] = 'userViewing'
