
Alter table [Lead]
	Add [SecondaryStatus] int
GO

-- Create Lead Secondary Status
CREATE TABLE [dbo].[LeadSecondaryStatus](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Color] [varchar](50),
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_LeadSecondaryStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- Insert Secondary status setting menu
INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Lead secondary status', 'Lead secondary status', 1, '/lead_secondary_status', 'leadsecondarystatus', 'mdi-list-status', (select Top(1) Order_No + 1 from [WebPage] where [Path] = '/lead_status'), 0, (select Id from [WebPage] where ModuleId = 'leadsettings'), 1, 'Lead secondary status', 'Lead secondary status')

GO