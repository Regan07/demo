INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
           ,[IsEnabled]
           ,[Path]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page])
     VALUES
           ('SMTP configuration'
           ,'SMTP konfigurasjon'
           ,'SMTP configuration'
           ,'SMTP configuration'
           ,1
           ,'/smtp_configuration'
           ,'mdi-email-sync'
           ,(Select Order_No from WebPage where Path = '/integrations')
           ,0
           ,(Select Parent_Id from WebPage where Path = '/integrations')
           ,1)

GO

CREATE TABLE [dbo].[OwnSmtpConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UseDefaultConfiguration] bit,
	[Server] varchar(255),
	[Port] int,
    [UseSsl] bit default(0),
    [UseDefaultCredentials] bit default(0),
    [UserName] varchar(255),
    [Password] varchar(255),
    [From] varchar(255),
    [Dev_Team_Emails] varchar(255),
    [Smtp2GoApiKey] varchar(255),
    [Smtp2GoApiBaseUrl] varchar(255),
    [ConnectionStatusMessage] varchar(MAX)
 CONSTRAINT [PK_OwnSmtpConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

Alter table SystemConfiguration
Add
	UseOwnSmtp bit
Go