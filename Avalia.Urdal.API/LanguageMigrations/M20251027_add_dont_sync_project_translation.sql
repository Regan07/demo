IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tripletex' AND [Key] = 'dontsyncproject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'tripletex', N'dontsyncproject', N'Don''t sync projects to Tripletex', N'Ikke synkroniser prosjekter til Tripletex')
END;
GO