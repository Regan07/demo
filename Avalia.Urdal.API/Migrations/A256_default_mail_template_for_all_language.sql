Update [DefaultMailContent] Set [Language] = 'no';

GO

INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Language])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'en' FROM [DefaultMailContent] Where [Language] = 'no';
Go


INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Language])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'po' FROM [DefaultMailContent] Where [Language] = 'no';
Go

INSERT INTO [DefaultMailContent] ([Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], [Language])
	SELECT [Action], [Content], [Subject], [ModifiedOn], [DefaultRecepients], 'sw' FROM [DefaultMailContent] Where [Language] = 'no';
Go