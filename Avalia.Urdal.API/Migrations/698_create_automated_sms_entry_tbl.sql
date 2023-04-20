CREATE TABLE [dbo].[AutomatedSmsEntry](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	NotifiedTime datetime,
	OrderId int,
	SmsSettingId int,
	EquipmentId int
 CONSTRAINT [PK_AutomatedSmsEntry] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO