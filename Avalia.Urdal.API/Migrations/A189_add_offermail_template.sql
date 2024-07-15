INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Mail status template', 'Mail status template', 'Mail status template', 'Mail status template', 1, '/offermail_templates', 'mdi-mail', 'mail_status_template',
		52, (select Parent_Id from WebPage where Path = '/offer_status'), 1, 0);
GO


CREATE TABLE [dbo].[OfferMailStatusTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AcceptedContent] [varchar](max) NULL,
	[ContactMeContent] [varchar](max) NULL,
	[DeclinedContent] [varchar](max) NULL,
	[ModifiedOn] [datetime] NULL,
	[ModifiedBy] int NULL
 CONSTRAINT [PK_OfferMailStatusTemplate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

INSERT INTO OfferMailStatusTemplate (AcceptedContent, ContactMeContent, DeclinedContent)
VALUES (
    (SELECT TOP (1) [No_Value] FROM [Translation] WHERE [SectionKey] = 'offer' AND [Key] = 'thanksForAccepting'),
    (SELECT TOP (1) [No_Value] FROM [Translation] WHERE [SectionKey] = 'offer' AND [Key] = 'contactMeOfferResponse'),
    (SELECT TOP (1) [No_Value] FROM [Translation] WHERE [SectionKey] = 'offer' AND [Key] = 'declinedText')
);