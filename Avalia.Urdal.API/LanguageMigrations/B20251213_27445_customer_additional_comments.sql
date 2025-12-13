IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'customer' AND [Key] = 'additionalComments1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'customer', N'additionalComments1', N'Additional Comments 1', N'Tilleggskommentar 1', N'Additional Comments 1', N'Additional Comments 1')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'customer' AND [Key] = 'additionalComments2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'customer', N'additionalComments2', N'Additional Comments 2', N'Tilleggskommentar 2', N'Additional Comments 2', N'Additional Comments 2')
END;
