IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'pofielddisabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'pofielddisabled', N'This field must be updated in PowerOffice', N'Feltet må oppdateres i PowerOffice', N'This field must be updated in PowerOffice', N'This field must be updated in PowerOffice')
END;