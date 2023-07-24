
INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Iframe dashaboard', 'Iframe dashaboard', 1, '/iframe_dashboard_config', 'iframe_dashboard', 'mdi-monitor-dashboard', 55, 0, 0, 1, 'Iframe dashaboard', 'Iframe dashaboard')

GO


CREATE TABLE [dbo].[IframeDashboard](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](255) NOT NULL,
	[Url] [varchar](MAX) NOT NULL,
	[Permission] [varchar](MAX),
	[IsActive] bit NOT NULL,
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int,
 CONSTRAINT [PK_IframeDashboard] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [User]
 ADD Default_Dashboard varchar(100)

GO

UPDATE [User] SET Default_Dashboard = 'default'

GO