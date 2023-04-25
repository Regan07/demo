GO
CREATE TABLE [dbo].[ProductionOrder](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number] [varchar](80) NULL,
	[Order_Date] [datetime] NULL,
	[Start_Date] [datetime] NULL,
	[End_Date] [datetime] NULL,
	[Delivery_Date] [datetime] NULL,
	[Element_Id] [int] NOT NULL,
	[Priority] [varchar](10) NULL,
	[Status] [varchar](20) NULL,
	[Comments] [varchar](max) NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[SaleOrderId] [int] NULL,
 CONSTRAINT [PK_ProductionOrder] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ProductionOrderItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Product_Id] [int] NOT NULL,
	[In_Production] [real] NULL,
	[Produced] [real] NULL,
	[Status] [varchar](20) NULL,
	[Date_On] [datetime] NULL,
	[User_Id] [int] NULL,
	[Comments] [varchar](500) NULL,
	[Production_State] [varchar](50) NULL,
	[ProductionItemId] [int] NULL,
	[WarehouseId] [int] NULL,
	[WIN_Number] [varchar](500) NULL,
	[LocationId] [int] NULL,
	[Is_Defect_Product] [bit] NULL,
	[Defect_Comments] [varchar](max) NULL,
	[BatchNumber] [varchar](max) NULL,
	[Sold_Qty] [float] NULL,
 CONSTRAINT [PK_ProductionOrderItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ProductionOrderItemHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductionOrderItem_Id] [int] NOT NULL,
	[Product_Id] [int] NOT NULL,
	[In_Production] [real] NULL,
	[Produced] [real] NULL,
	[Status] [varchar](20) NULL,
	[Date_On] [datetime] NULL,
	[User_Id] [int] NULL,
	[Created_On] [datetime] NULL,
	[Comments] [varchar](500) NULL,
	[ProductionItemId] [int] NULL,
	[WarehouseId] [int] NULL,
	[WIN_Number] [varchar](500) NULL,
	[LocationId] [int] NULL,
	[Is_Defect_Product] [bit] NULL,
	[Defect_Comments] [varchar](max) NULL,
	[BatchNumber] [varchar](max) NULL,
 CONSTRAINT [PK_ProductionOrderItemHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ProductionProduct](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Product_Id] [int] NOT NULL,
	[Quantity] [real] NULL,
	[Remaining_Qty] [real] NULL,
	[Comments] [varchar](max) NULL,
	[Started_On] [datetime] NULL,
 CONSTRAINT [PK_ProductionProduct] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ReturnForm](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Label] [varchar](255) NULL,
	[CompanyName] [varchar](255) NULL,
	[CompanyNumber] [varchar](255) NULL,
	[Email] [varchar](255) NULL,
	[Mobile] [varchar](255) NULL,
	[WIN_Numbers] [varchar](max) NULL,
	[Description] [varchar](max) NULL,
	[CreatedAt] [datetime] NULL,
	[UpdatedAT] [datetime] NULL,
	[Deviation_Id] [int] NULL,
 CONSTRAINT [PK_ReturnForm] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ReturnProduction](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Product_Production_Id] [int] NOT NULL,
	[Date] [datetime] NOT NULL,
	[Status] [varchar](20) NULL,
 CONSTRAINT [PK_ReturnProduction] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ReturnProductionHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Product_Production_Id] [int] NOT NULL,
	[Date_On] [datetime] NULL,
	[Content] [varchar](max) NULL,
	[Created_On] [datetime] NULL,
 CONSTRAINT [PK_ReturnProductionHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[ReturnProductionItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ReturnProduction_Id] [int] NOT NULL,
	[Product_Id] [int] NOT NULL,
	[Qty] [real] NULL,
	[Comments] [varchar](255) NULL,
	[WarehouseId] [int] NULL,
	[LocationId] [int] NULL,
	[Section] [varchar](10) NULL,
	[BatchNumber] [varchar](max) NULL,
 CONSTRAINT [PK_ReturnProductionItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[Product]
Add [Workflow_Id] int,
[WIN_Prefix] varchar(255),
[AkontoValue] decimal(18, 2),
[AvailableForChecklist] bit;

GO

ALTER TABLE [dbo].[ProductPackage]
Add [IsCopyWin] bit,
[Operation_Type] varchar(50);