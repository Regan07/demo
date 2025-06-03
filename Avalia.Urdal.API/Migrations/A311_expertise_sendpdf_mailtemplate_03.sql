DELETE FROM [dbo].[DefaultMailContent] WHERE [Action] = 'expense_sendpdf_email';
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject], [Language]) VALUES (N'expense_sendpdf_email', '<p><strong>Hi {SenderName},</strong></p><p><strong>Please find attached the expense report generated on {DateTime}</strong></p>', 'Rapport Utlegg', 'en')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject], [Language]) VALUES (N'expense_sendpdf_email', '<p><strong>Hi {SenderName},</strong></p><p><strong>Please find attached the expense report generated on {DateTime}</strong></p>', 'Rapport Utlegg', 'no')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject], [Language]) VALUES (N'expense_sendpdf_email', '<p><strong>Hi {SenderName},</strong></p><p><strong>Please find attached the expense report generated on {DateTime}</strong></p>', 'Rapport Utlegg', 'sw')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject], [Language]) VALUES (N'expense_sendpdf_email', '<p><strong>Hi {SenderName},</strong></p><p><strong>Please find attached the expense report generated on {DateTime}</strong></p>', 'Rapport Utlegg', 'po')
GO