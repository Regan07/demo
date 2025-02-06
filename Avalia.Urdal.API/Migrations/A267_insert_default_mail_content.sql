INSERT [dbo].[DefaultMailContent] ([Action], [Subject], [Content]) VALUES (N'invoice_send_credit_note',
						('Kreditnota {Number}'),
						(Select TOP 1 [Content] from  DefaultMailContent Where [Action] = 'invoice_send_invoice'));