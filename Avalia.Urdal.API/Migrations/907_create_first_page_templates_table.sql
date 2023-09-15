CREATE TABLE [dbo].[FirstPageTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](200) NOT NULL,
	[HtmlContent] [varchar](max) NULL,
	[TemplateRef] [varchar](max),
	[IsActive] bit default 0,
 CONSTRAINT [PK_FirstPageTemplate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
	VALUES ('First page templates', 'First page templates', 'First page templates', 'First page templates', 1, '/first_page_template', 'first_page_template', 'mdi-file-replace', 25, 0, 0, 1)
GO
