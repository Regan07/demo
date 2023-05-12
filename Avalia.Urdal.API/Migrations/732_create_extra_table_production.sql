
CREATE TABLE [dbo].[OrderModelYear](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ModelYear] [int] NOT NULL,
	[StartYear] [int] NULL,
	[Count] [int] NULL,
	[ProductIdd] [int] NULL,
	[ModelId] [int] NULL,
 CONSTRAINT [PK_OrderModelYear] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE PROCEDURE [dbo].[P_SearchForWINNumbers]
	-- Add the parameters for the stored procedure here
	@term varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT TOP (50) WIN_Number
	From [dbo].ProductionOrderItem
	WHERE  WIN_Number LIKE '%'+@term+'%'
	ORDER BY WIN_Number
END

GO

ALTER TABLE [OrderOverview]
	ADD WIN_Number varchar(100);

GO

CREATE TABLE [dbo].[ProductionStockHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Date] [datetime] NOT NULL,
	[Transaction_Type] [varchar](40) NOT NULL,
	[Product_Id] [int] NOT NULL,
	[Weight] [real] NOT NULL,
	[Qty_Change] [real] NOT NULL,
	[Stock_Before] [real] NOT NULL,
	[Stock_After] [real] NOT NULL,
	[Transaction_Ref_Id] [int] NULL,
 CONSTRAINT [PK_StockHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [WarehouseReceivedOrder]
	ADD IsFromProductionOrder bit;

GO
