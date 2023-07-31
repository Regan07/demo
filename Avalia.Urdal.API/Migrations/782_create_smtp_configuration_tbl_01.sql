CREATE TABLE [dbo].[SmtpConfigurationSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UseDefaultConfiguration] bit,
	ApiKey varchar(100),
	WebhookId int
 CONSTRAINT [PK_SmtpConfigurationSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT INTO [dbo].[SmtpConfigurationSetting]
           ([UseDefaultConfiguration])
     VALUES
           (1)
Go