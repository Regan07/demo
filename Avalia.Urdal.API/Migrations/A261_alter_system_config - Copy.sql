﻿INSERT INTO [dbo].[SystemConfiguration_V2]
           ([KeyName]
           ,[Value])
     VALUES
           ('EnableCommercialInvoice', 'false');
GO

CREATE TABLE [dbo].[CommercialInvoice](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[CreatedOn] [datetime] NULL,
	[CreatedBy] [int] NULL,
 CONSTRAINT [PK_CommercialInvoice] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE OrderOverview
	ADD CommercialInvoiceId int;

GO

INSERT INTO [dbo].[ProcedureMigrations]
    ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);