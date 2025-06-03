DELETE FROM [dbo].[DefaultMailContent] WHERE [Action] = 'expense_sendpdf_email';
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject]) VALUES (N'expense_sendpdf_email', '<p><strong>Hi {SenderName},</strong></p><p><strong>Please find attached the expense report generated on {DateTime}</strong></p>', 'Rapport Utlegg')