IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'budgettype')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'budgettype', N'Budget type', N'Budsjett type', N'Budget type', N'Budget type')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'budgettypeperorder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'budgettypeperorder', N'Per order', N'Per ordre', N'Per order', N'Per order')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'budgettypeperemployee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'budgettypeperemployee', N'Per employee', N'Per ansatt', N'Per employee', N'Per employee')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'notifyat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'notifyat', N'Notify at', N'Varsel ved', N'Notify at', N'Notify at')
END


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'donotpermitaddhours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'donotpermitaddhours', N'Do not permit to add hours/cost above estimate.', N'Timer og kostnader kan ikke overskride estimat.', N'Do not permit to add hours/cost above estimate.', N'Do not permit to add hours/cost above estimate.')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'notallowedtoaddhours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'notallowedtoaddhours', N'The amount will exceed the budget. Contact Project responsible.', N'Verdien er over budsjettet. Ta kontakt med prosjekt ansvarlig.', N'The amount will exceed the budget. Contact Project responsible.', N'The amount will exceed the budget. Contact Project responsible.')
END
