IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'permissions' AND [Key] = 'equipmentCreateEqCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'permissions', N'equipmentCreateEqCategory',
        N'Create equipment category',
        N'Create equipment category',
        N'Create equipment category',
        N'Create equipment category')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'permissions' AND [Key] = 'equipmentCreateFabricate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'permissions', N'equipmentCreateFabricate',
        N'Create fabricate',
        N'Create fabricate',
        N'Create fabricate',
        N'Create fabricate')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'permissions' AND [Key] = 'equipmentCreateModel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'permissions', N'equipmentCreateModel',
        N'Create model',
        N'Create model',
        N'Create model',
        N'Create model')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'permissions' AND [Key] = 'equipmentCreateEqStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'permissions', N'equipmentCreateEqStatus',
        N'Create equipment status',
        N'Create equipment status',
        N'Create equipment status',
        N'Create equipment status')
END;