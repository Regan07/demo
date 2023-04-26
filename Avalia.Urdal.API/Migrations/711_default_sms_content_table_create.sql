CREATE TABLE [dbo].[DefaultSmsContent](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	Action varchar(200),
	Content varchar(max),
	ModifiedOn datetime
 CONSTRAINT [PK_DefaultSmsContent] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO