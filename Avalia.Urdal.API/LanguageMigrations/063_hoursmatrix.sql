IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hourcostmatrix' AND [Key] = 'price')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hourcostmatrix', N'price', N'Price', N'Sats', N'Price', N'Price')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hourcostmatrix' AND [Key] = 'tableinfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hourcostmatrix', N'tableinfo', 
    N'These values will override the default value set for the worktype. Leave the value blank if you want to use the default worktype value.',
    N'Verdiene i tabellen vil overstyre standard verdi for arb.type. La feltet stå tomt hvis standard verdi for arb.type skal brukes.',
    N'These values will override the default value set for the worktype. Leave the value blank if you want to use the default worktype value.',
    N'These values will override the default value set for the worktype. Leave the value blank if you want to use the default worktype value.')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hourcostmatrix' AND [Key] = 'worktypeinfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hourcostmatrix', N'worktypeinfo',
    N'This value can be overridden per employee. See Timer\Employee rates.',
    N'Denne verdien kan bli overstyrt per ansatt. Se Timer\Satser per ansatt',
    N'This value can be overridden per employee. See Timer\Employee rates.',
    N'This value can be overridden per employee. See Timer\Employee rates.')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hourcostmatrix' AND [Key] = 'fixedpriceinfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hourcostmatrix',N'fixedpriceinfo',
    N'If a salesprice defined per employee, this option will override it.',
    N'Dette valget vil overstyre eventuelle satser satt per ansatt.',
    N'If a salesprice defined per employee, this option will override it.',
    N'If a salesprice defined per employee, this option will override it.')
END