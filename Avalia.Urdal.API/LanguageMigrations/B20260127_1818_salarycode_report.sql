IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'groupbyemployeeandpayitemcode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'groupbyemployeeandpayitemcode',
        N'Group by employee and worktype',
        N'Group by employee and worktype',
        N'Group by employee and worktype',
        N'Group by employee and worktype')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scEmployeeNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scEmployeeNo',
        N'EmployeeNo',
        N'EmployeeNo',
        N'EmployeeNo',
        N'EmployeeNo')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scDepartmentCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scDepartmentCode',
        N'DepartmentCode',
        N'DepartmentCode',
        N'DepartmentCode',
        N'DepartmentCode')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scProjectCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scProjectCode',
        N'ProjectCode',
        N'ProjectCode',
        N'ProjectCode',
        N'ProjectCode')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scPayItemCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scPayItemCode',
        N'PayItemCode',
        N'PayItemCode',
        N'PayItemCode',
        N'PayItemCode')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scRate',
        N'Rate',
        N'Rate',
        N'Rate',
        N'Rate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scAmount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scAmount',
        N'Amount',
        N'Amount',
        N'Amount',
        N'Amount')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scQuantity')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scQuantity',
        N'Quantity',
        N'Quantity',
        N'Quantity',
        N'Quantity')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scComment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scComment',
        N'Comment',
        N'Comment',
        N'Comment',
        N'Comment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'scPersonType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'reports',
        N'scPersonType',
        N'PersonType',
        N'PersonType',
        N'PersonType',
        N'PersonType')
END;