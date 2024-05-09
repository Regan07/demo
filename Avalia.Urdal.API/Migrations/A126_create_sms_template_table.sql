CREATE TABLE [dbo].[SmsTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Module] int,
	[Title] [varchar](1000) NULL,
	[Body] [varchar](1000) NULL,
	[IsActive] [bit],
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int
 CONSTRAINT [PK_SmsTemplate] PRIMARY KEY CLUSTERED 
(
[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO



INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
	VALUES ('Sms templates', 'Sms templates', 'Sms templates', 'Sms templates', 1, '/sms_templates', 'sms_template', 'mdi-message-fast', 25, 0, 0, 1)

GO