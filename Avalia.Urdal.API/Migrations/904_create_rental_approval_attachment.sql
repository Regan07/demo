CREATE TABLE [dbo].[RentalApprovalAttachment_File](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FileName] [varchar](500) NULL,
	[FilePath] [varchar](2000) NULL,
	[Storage_Types] [int] NULL,
	[RentalApproval_Id] [int] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_RentalApprovalAttachment_File] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
