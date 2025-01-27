INSERT [dbo].[DefaultMailContent] ([Action], [Subject], [Content]) VALUES (N'invoice_send_credit_note',
						(Select TOP 1 [Subject] from  DefaultMailContent Where [Action] = 'invoice_send_invoice'),
						(Select TOP 1 [Content] from  DefaultMailContent Where [Action] = 'invoice_send_invoice'));

Go

Update [DefaultMailContent] Set [Language] = 'no' Where [Action] = 'invoice_send_credit_note';

GO

INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Language])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'en' FROM [DefaultMailContent] Where [Language] = 'no' And [Action] = 'invoice_send_credit_note';
Go

INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Language])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'po' FROM [DefaultMailContent] Where [Language] = 'no' And [Action] = 'invoice_send_credit_note';
Go


INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Language])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'sw' FROM [DefaultMailContent] Where [Language] = 'no' And [Action] = 'invoice_send_credit_note';
Go