INSERT [dbo].[DefaultMailContent] ([Action], [Subject], [Content]) VALUES (N'invoice_send_credit_note',
						(Select TOP 1 [Subject] from  DefaultMailContent Where [Action] = 'invoice_send_invoice'),
						(Select TOP 1 [Content] from  DefaultMailContent Where [Action] = 'invoice_send_invoice'));