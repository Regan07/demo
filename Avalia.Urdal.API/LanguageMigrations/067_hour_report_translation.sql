IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'selectEmployeeDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'selectEmployeeDepartment',
        N'Select employee department',
        N'Velg ansattavdeling',
        N'Select employee department',
        N'Select employee department'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'selectOrderDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'selectOrderDepartment',
        N'Select department for order',
        N'Velg ordreavdeling',
        N'Select department for order',
        N'Select department for order'
    )
END
