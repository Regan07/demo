INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (N'Document prefixes', N'Dokument navn', 1, N'/document_name', NULL, NULL, N'mdi-file-document-edit-outline', 58, 0, (select Parent_Id from [WebPage] where Path = '/system_config'), 1)

GO

CREATE TABLE [dbo].[DocumentFileName](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DocumentKey] varchar(255),
	[DocumentName] varchar(255),
	[Type] int,
	[UpdatedBy] int,
	[UpdatedOn] datetime,
 CONSTRAINT [PK_DocumentFileName] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

INSERT INTO [DocumentFileName] ([DocumentKey], [DocumentName], [Type], [UpdatedBy], [UpdatedOn])
VALUES 
('ORDER_CONFIRMATION', 'Ordrebekreftelse', 1, 1, GETDATE()),
('SERVICE_REPORT', 'Servicerapport', 2, 1, GETDATE()),
('SERVICE_REPORT_WITH_CHECKLIST', 'Servicerapport_m_sjekklister', 3, 1, GETDATE()),
('PROFORMA_INVOICE', 'Proformafaktura', 9, 1, GETDATE()),
('PACKING_SLIP', 'Pakkseddel', 6, 1, GETDATE()),
('OFFER', 'Tilbud', 14, 1, GETDATE())