CREATE TABLE [dbo].[OrderImages](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[File_Name] [varchar](255) NOT NULL,
	[File_Path] [varchar](max) NULL,
	[Comment] [varchar](max)  NULL,
	[Type_Id] [int]  NULL,
	[Created_On] [datetime] NULL,
	[Created_By] [int] NULL,
 CONSTRAINT [PK_OrderImages] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
