
CREATE TABLE [dbo].[MaterialSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[Name] [varchar](255) NULL,
	[IsActive] [bit] NOT NULL,
	[MaterialType] int NOT NULL,
 CONSTRAINT [PK_MaterialSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[CodeGeneratedMaterial](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[OrderOverviewId] [int] NOT NULL,
	[CreatedOn] [datetime] NULL,
	[CreatedBy] [int] NULL,
	[UpdatedOn] [datetime] NULL,
	[UpdatedBy] [int] NULL,
 CONSTRAINT [PK_CodeGeneratedMaterial] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

--SETTINGS--
INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Material settings', N'Materiale', N'Material settings', N'Material settings', 0, N'materialsettings', '/material_settings' ,N'mdi-television-guide', (Select (Order_No) From WebPage where Path = '/product_units'), 0, (Select (Parent_Id) From WebPage where Path = '/product_units'), 1, 'layout.materialSettings')
GO


ALTER TABLE Contact
	ADD Receive_Certificate bit;

GO

ALTER TABLE CustomerAddress
	ADD PostBox varchar(30),
		Notes varchar(255),
		Latitude int,
		Longitude int;

GO

ALTER TABLE Customer
	ADD Leadtime real,
		Customer_Industry int,
		ShipmentId int,
		[State] int,
		PaymentMethod1 int,
		DeliveryTerms_Id int;

GO

--CRM
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('customer', 'homepage', 'message.customer.homepage', 28, 0, 0, 'field'),
	('customer', 'location', 'message.deviations.location', 28, 0, 0, 'field'),
	('customer', 'customer_industry', 'message.customer.industry', 28, 0, 0, 'field'),
	('customer', 'shipment', 'message.customer.shipment', 28, 0, 0, 'field'),
	('customer', 'state', 'message.customer.state', 28, 0, 0, 'field'),
	('customer', 'paymentmethod1', 'message.customer.paymentmethod1', 28, 0, 0, 'field'),
	('customer', 'deliveryterms_id', 'message.order.deliveryTerm', 28, 0, 0, 'field'),
	('customer', 'leadtime', 'message.product.leadTime', 31, 0, 0, 'field');
GO

ALTER TABLE Product
	ADD [Code] [varchar](10) NULL,
	[CodeType] [varchar](50) NULL,
	[MaterialId] [int] NULL,
	[Dim] [varchar](10) NULL,
	[CarbonSleeveProductId] [int] NULL,
	[StainlessSleeveProductId] [int] NULL;

GO

ALTER TABLE [Order]
	ADD DeliveryTerms_Id int,
		PaymentMethod1 int,
		StoreSales bit,
		DeliveryDate datetime,
		Our_Reference int;

GO

ALTER TABLE [Offer]
	ADD DeliveryTerms_Id int,
		PaymentMethod1 int,
		Probability int,
		StoreSales bit,
		DeliveryDate datetime,
		InvoiceTo int;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('offer', 'probability', 'message.order.probability', 15, 0, 0, 'field'),
	('offer', 'deliveryterms_id', 'message.order.deliveryTerm', 13, 0, 0, 'field'),
	('offer', 'paymentmethod1', 'message.customer.paymentmethod1', 14, 0, 0, 'field'),
	('offer', 'deliverydate', 'message.order.deliveryDate', 15, 0, 0, 'field'),
	('offer', 'invoiceto', 'message.customer.invoiceTo', 6, 0, 0, 'field');
GO

--ORDER
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('order', 'deliveryterms_id', 'message.order.deliveryTerm', 6, 0, 0, 'field'),
	('order', 'paymentmethod1', 'message.customer.paymentmethod1', 18, 0, 0, 'field'),
	('order', 'storesales', 'message.orders.storeSales', 34, 0, 0, 'field'),
	('order', 'our_reference', 'message.invoice.ourReference', 7, 0, 0, 'field'),
	('order', 'deliverydate', 'message.order.deliveryDate', 29, 0, 0, 'field');
GO


ALTER TABLE OrderOverview
	ADD AttachDataSheet bit,
		GeneratedCode varchar(50);

GO

ALTER TABLE OrderProduct
	ADD AttachDataSheet bit,
		GeneratedCode varchar(50);

GO

ALTER TABLE Invoice
	ADD IsVipps bit,
		ExportedForXledger bit,
		ExportedForNordea bit,
		PaymentMethod1 int,
		[DeliveryTerms_Id] int,
		DeliveryTermName varchar(255),
		PaymentMethodBankDetailData varchar(MAX);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);

GO


CREATE TABLE [dbo].[Certificate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[Number] [int] NULL,
	[Date] [datetime] NULL,
	[Supplier] [varchar](255) NULL,
	[Signature] [varchar](max) NULL,
 CONSTRAINT [PK_Certificate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[CertificateNumberTrack](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number] [int] NULL,
 CONSTRAINT [PK_CertificateNumberTracker] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[CertificateProduct](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CertificateId] [int] NOT NULL,
	[LineNumber] [int] NULL,
	[ProductId] [int] NULL,
	[BatchNumber] [varchar](max) NULL,
 CONSTRAINT [PK_CertificateProduct] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderCertificateProducts.sql' ,0);
GO

ALTER TABLE SystemConfiguration
	ADD Certificate_Info varchar(255);

GO

CREATE TABLE [dbo].[PaymentMethod](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] bit NOT NULL,
	[IsDefault] bit NOT NULL,
	[IsFactoring] bit NULL,
	[FactoringDefaultText] varchar(MAX)
 CONSTRAINT [PK_PaymentMethod] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Country](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](250) NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[Number] [int] NOT NULL,
	[CurrencyCode] [varchar](10) NULL,
 CONSTRAINT [PK_Country] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[DeliveryTerm](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NOT NULL,
 CONSTRAINT [PK_DeliveryTerm] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[PaymentMethodBankDetail](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	PaymentMethod1Id int NOT NULL,
	Financial_Payment_Identifier varchar(255),
	Financial_Payment_Identifier_International varchar(255),
	Financial_Institution_Branch  varchar(255),
	IsActive bit not null,
 CONSTRAINT [PK_PaymentMethodBankDetail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

--SETTINGS--
INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Payment method 1', N'Payment method 1', N'Payment method 1', N'Payment method 1', 0, N'paymentmethod_1', '/paymentmethod_1' ,N'mdi-application-cog', (Select (Order_No) From WebPage where Path = '/system_config'), 0, (Select (Parent_Id) From WebPage where Path = '/system_config'), 1, 'settings.paymentMethod1')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Payment method1 bank', N'Payment method1 bank', N'Payment method1 bank', N'Payment method1 bank', 0, N'paymentmethod_bank', '/paymentmethod_bank_settings' ,N'mdi-bank-plus', (Select (Order_No) From WebPage where Path = '/system_config'), 0, (Select (Parent_Id) From WebPage where Path = '/system_config'), 1, 'settings.paymentMethod1Bank')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Delivery terms', N'Delivery terms', N'Delivery terms', N'Delivery terms', 0, N'delivery_terms', '/delivery_terms' ,N'mdi-truck', (Select (Order_No) From WebPage where Path = '/customer_priority'), 0, (Select (Parent_Id) From WebPage where Path = '/customer_priority'), 1, 'order.deliveryTerm')
GO

CREATE TABLE [dbo].[CustomerIndustry](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NOT NULL,
 CONSTRAINT [PK_CustomerIndustry] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Customer industry', N'Customer industry', N'Customer industry', N'Customer industry', 0, N'customer_industry', '/customer_industry' ,N'mdi-factory', (Select (Order_No) From WebPage where Path = '/customer_priority'), 0, (Select (Parent_Id) From WebPage where Path = '/customer_priority'), 1, 'customer.industries')
GO

-- ENABLE/DISABLE OPTIONS!
INSERT INTO [dbo].[SystemConfiguration_V2]
           ([KeyName]
           ,[Value])
     VALUES
           ('EnableHoseGeneration', 'false'),
		   ('EnableCertificateGeneration', 'false'),
		   ('EnableVippsPayment', 'false'),
		   ('EnableOrderProductonList', 'false'),
		   ('EnableLabelGeneration', 'false'),
		   ('EnablePaymentMethod1', 'false'),
		   ('EnableStoreSales', 'false'),
		   ('EnableCustomerAddon', 'false'),
		   ('EnableCustomerNetPrice', 'false'),
		   ('EnableOfferProbability', 'false'),
		   ('ImageForLabelGeneration', '');
GO

CREATE TABLE [dbo].[FactoringConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[InvoiceFactoringMail_Email] [varchar](255) NULL,
	[InvoiceFactoringMail_Subject] [varchar](255) NULL,
	[InvoiceFactoringMail_Body] [varchar](max) NULL,
	[InvoiceFactoringSOAPUrl] [varchar](max) NULL,
	[InvoiceFactoringSOAPAction] [varchar](max) NULL,
	[InvoiceFactoringSOAPAuthCode] [varchar](max) NULL,
	[InvoiceFactoringSOAPClientId] [varchar](max) NULL
 CONSTRAINT [PK_FactoringConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[XledgerConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[InvoiceXledgerMail_Email] [varchar](255) NULL,
	[InvoiceXledgerMail_Subject] [varchar](255) NULL,
	[InvoiceXledgerMail_Body] [varchar](max) NULL
 CONSTRAINT [PK_XledgerConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE SystemConfiguration_V2
ALTER COLUMN [Value] varchar(MAX);
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Turnover report', N'Turnover report', N'Turnover report', N'Turnover report', 0, N'turnover_report', '/turnover_report' ,N'mdi-currency-usd', (Select (Order_No) From WebPage where Path = '/invoice_report'), 0, (Select (Parent_Id) From WebPage where Path = '/invoice_report'), 1, 'reports.turnOverReport')
GO

INSERT INTO [DashboardChart]
	(ChartName, Title, SortOrder, IsEnabled, Module)
	VALUES ('topcustomers', 'message.dashboard.topCustomers', 13, 0, 'dashboard');
GO

INSERT INTO [DashboardChart]
	(ChartName, Title, SortOrder, IsEnabled, Module)
	VALUES ('store_vs_web', 'message.dashboard.storeVsWeb', 14, 0, 'dashboard');
GO

INSERT INTO [DashboardChart]
	(ChartName, Title, SortOrder, IsEnabled, Module)
	VALUES ('turnoverreport', 'message.reports.turnOverReport', 15, 0, 'dashboard');
GO

ALTER TABLE [OfferStatusList]
	ADD Probability int;