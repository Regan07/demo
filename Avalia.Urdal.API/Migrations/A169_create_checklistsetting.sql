CREATE TABLE [dbo].[ChecklistApiSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AccessToken] [varchar](255) NULL
 CONSTRAINT [PK_ChecklistApiSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

GO

--Insert default value
INSERT INTO [dbo].[ChecklistApiSetting]
           ([AccessToken])
     VALUES
           ('805b86aa-17a1-45cd-ad11-6f7184b9e4ba')
GO
