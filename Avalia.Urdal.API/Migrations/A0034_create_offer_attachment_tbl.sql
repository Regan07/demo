CREATE TABLE [dbo].[OfferAttachmentFile](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FileName] [varchar](2000) NULL,
	[FilePath] [varchar](2000) NULL,
	[Storage_Types] [int] NULL,
	[Offer_Id] [int] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_OfferAttachmentFile] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];