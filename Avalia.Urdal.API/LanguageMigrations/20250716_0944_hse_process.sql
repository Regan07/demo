IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'process' AND [Key] = 'useMermaid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'process', N'useMermaid', N'Use mermaid', N'Use mermaid', N'Use mermaid', N'Use mermaid')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'process' AND [Key] = 'mermaidCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'process', N'mermaidCode', N'Mermaid Diagram Code', N'Mermaid Diagram Code', N'Mermaid Diagram Code', N'Mermaid Diagram Code')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'process' AND [Key] = 'invalidMermaidCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'process', N'invalidMermaidCode', N'Invalid/Not supported Mermaid code detected', N'Invalid/Not supported Mermaid code detected', N'Invalid/Not supported Mermaid code detected', N'Invalid/Not supported Mermaid code detected')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'process' AND [Key] = 'mermaidLearnTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'process', N'mermaidLearnTitle', N'Learn how to use Mermaid diagrams', N'Learn how to use Mermaid diagrams', N'Learn how to use Mermaid diagrams', N'Learn how to use Mermaid diagrams')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'process' AND [Key] = 'mermaidLearnDesc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'process', N'mermaidLearnDesc', N'For integration tips, syntax examples, and live previews, visit the official Mermaid playground:', N'For integration tips, syntax examples, and live previews, visit the official Mermaid playground:', N'For integration tips, syntax examples, and live previews, visit the official Mermaid playground:', N'For integration tips, syntax examples, and live previews, visit the official Mermaid playground:')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'process' AND [Key] = 'mermaidLearnLinkText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'process', N'mermaidLearnLinkText', N'Mermaid Live Editor', N'Mermaid Live Editor', N'Mermaid Live Editor', N'Mermaid Live Editor')
END;