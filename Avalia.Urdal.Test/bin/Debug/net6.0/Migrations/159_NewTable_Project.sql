IF OBJECT_ID(N'dbo.Project', N'U') IS NOT NULL  
   DROP TABLE [dbo].[Project];  
Go
CREATE TABLE [dbo].[Project](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number]  [varchar](255) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[StartDate] [datetime] NULL,
	[EndDate] [datetime] NULL,
	[Address1] [varchar](255)  NULL,
	[Address2] [varchar](255)  NULL,
	[Category_Id] [int] NULL,
	[Status] [int] NULL,
	[Responsible_Id] [int] NULL,
	[Description] [varchar](max) NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[ProjectLead_Id] [int] NULL,
	[Customer_Id] [int] NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Created_On] [datetime] NULL,
	[Created_By] [int] NULL,
	[Responsible_Status] [varchar](255) NULL
		
 CONSTRAINT [PK_Project] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

