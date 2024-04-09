CREATE TABLE [dbo].[OpenDocument](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SharePointId] [varchar](255) NULL,
	[AzurePath] varchar(2000) NULL,
	[ShowInCustomerPortal] [bit],
	[ShowInPublic] [bit]
 CONSTRAINT [PK_OpenDocument] PRIMARY KEY CLUSTERED 
(
[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

