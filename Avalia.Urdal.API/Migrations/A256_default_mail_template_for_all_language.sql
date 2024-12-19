Update [DefaultMailContent] Set [Langugae] = 'no';

GO

INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Langugae])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'en' FROM [DefaultMailContent] Where [Langugae] = 'no';
Go


INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Langugae])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'po' FROM [DefaultMailContent] Where [Langugae] = 'no';
Go

INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Langugae])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'sw' FROM [DefaultMailContent] Where [Langugae] = 'no';
Go