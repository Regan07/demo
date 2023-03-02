CREATE TABLE [dbo].[ShopboxBasket](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Uid] [int] NOT NULL,
	[Type] [int] NULL,
	[Type_Text] [varchar](255) NOT NULL,
	[Total_Amount] [float] NULL,
	[Client] [int] NULL,
	[Discount] [float] NULL,
	[Customer] [varchar](255) NULL,
	[Order_Id] [int] NULL,
	[Creation_Time] [decimal](18, 0) NULL,
	[Total_No_Discount] [float] NULL,
	[Is_Invoiced] [bit] NULL,
	[Invoice_Id] [int] NULL,
	[Order_Date] [datetime] NULL,
	[Order_Hash] [varchar](max) NULL,
	[Is_Cancelled] [bit] NULL,
	[Created_Time_Formated] [datetime] NULL,
	[Modified_At] [datetime] NULL,
	[IdRef] [varchar](max) NULL,
 CONSTRAINT [PK_ShopboxBasket] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

CREATE TABLE [dbo].[ShopboxBasketItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Basket_Id] [varchar](255) NOT NULL,
	[Uid] [int] NOT NULL,
	[Quantity] [varchar](50) NOT NULL,
	[Product] [int] NULL,
	[Total] [float] NULL,
	[Discount] [float] NULL,
	[Custom_Price] [float] NULL,
	[Total_No_Tax] [float] NULL,
	[Tax] [float] NULL,
	[Vat_Percentage] [float] NULL,
	[Total_No_Discount] [float] NULL,
	[Selling_Price] [float] NULL,
	[Selling_Price_No_Discount] [float] NULL,
	[Name] [varchar](255) NULL,
	[Product_Name] [varchar](255) NULL,
	[Modified_At] [datetime] NULL,
	[BasketIdRef] [varchar](max) NULL,
	[IdRef] [varchar](max) NULL,
 CONSTRAINT [PK_ShopboxBasketItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

CREATE TABLE [dbo].[OpencartSaleOrder](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[order_id] [int] NOT NULL,
	[invoice_no] [int] NOT NULL,
	[invoice_prefix] [varchar](255) NOT NULL,
	[store_id] [int] NOT NULL,
	[store_name] [varchar](255) NULL,
	[store_url] [varchar](255) NULL,
	[customer_id] [int] NOT NULL,
	[payment_method] [varchar](255) NULL,
	[comment] [varchar](255) NULL,
	[tracking] [varchar](255) NULL,
	[currency_id] [int] NOT NULL,
	[currency_code] [varchar](50) NULL,
	[date_added] [date] NULL,
	[date_modified] [date] NULL,
	[shipping_total] [decimal](18, 0) NULL,
	[item_total_tax] [decimal](18, 0) NULL,
	[item_total_exclude_tax] [decimal](18, 0) NULL,
	[subtotal] [decimal](18, 0) NULL,
	[total] [decimal](18, 0) NULL,
 CONSTRAINT [PK_OpencartSaleOrder1] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[OpencartSaleOrderItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SaleOrderId] [varchar](255) NOT NULL,
	[order_product_id] [int] NOT NULL,
	[product_id] [int] NOT NULL,
	[quantity] [int] NOT NULL,
	[price_formated] [varchar](255) NULL,
	[price] [decimal](18, 0) NULL,
	[price_exclude_tax] [decimal](18, 0) NULL,
	[total_formated] [varchar](255) NULL,
	[total] [decimal](18, 0) NULL,
	[total_exclude_tax] [decimal](18, 0) NULL,
	[total_tax] [decimal](18, 0) NULL,
	[Modified_At] [datetime] NULL,
 CONSTRAINT [PK_OpencartSaleOrderItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE PROCEDURE [dbo].[P_PaginateShopboxBaskets]
	-- Add the parameters for the stored procedure here
	@offset int,
	@customerid int,
	@type int,
	@status int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	ShopboxBasket.Id,
	ShopboxBasket.Uid,
	ShopboxBasket.Type,
	ShopboxBasket.Type_Text,
	ShopboxBasket.Total_Amount,
	ShopboxBasket.Client,
	ShopboxBasket.Discount,
	ShopboxBasket.Customer,
	ShopboxBasket.Order_Id,
	ShopboxBasket.Creation_Time,
	ShopboxBasket.Total_No_Discount,
	ShopboxBasket.Is_Invoiced,
	ShopboxBasket.Invoice_Id,
	ShopboxBasket.Order_Date,
	ShopboxBasket.Order_Hash,
	ShopboxBasket.Is_Cancelled,
	Customer.Name as CustomerName,
	IIF(@customerid = 0, @customerid, ShopboxBasket.Customer) AS CustomerFilter,
	IIF(@type = -1, @type, ShopboxBasket.Type) AS TypeFilter,
	IIF(@status = 0, @status, 
		IIF(@status = 1, 
			IIF(ShopboxBasket.Is_Invoiced = 1, @status, 0), 
				IIF(@status = 2, IIF(ShopboxBasket.Is_Invoiced is null OR ShopboxBasket.Is_Invoiced = 0, @status, 0), 0) 
				)
			) AS StatusFilter
	
	FROM ShopboxBasket
	LEFT JOIN Customer ON ShopboxBasket.Customer = @customerid) 

	SELECT 
	Records.Id,
	Records.Uid,
	Records.Type,
	Records.Type_Text,
	Records.Total_Amount,
	Records.Client,
	Records.Customer,
	Records.Discount,
	Records.Order_Id,
	Records.Creation_Time,
	Records.Total_No_Discount,
	Records.Is_Invoiced,
	Records.Invoice_Id,
	Records.Order_Date,
	Records.Order_Hash,
	Records.Is_Cancelled,
	Records.CustomerName,
	count(Id) over() as Total
	FROM Records
	WHERE
	TypeFilter = @type
	AND StatusFilter = @status
	AND CustomerFilter = @customerid
	AND (
        CustomerName LIKE '%'+@search+'%'
		OR Uid LIKE '%'+@search+'%'
		OR Order_Id LIKE '%'+@search+'%'
		OR Order_Date LIKE '%'+@search+'%'
		OR Type_Text LIKE '%'+@search+'%'
    )
	ORDER BY
	CASE WHEN @sortcolumn = 'order_id' AND @order = 0 THEN Order_Id END ASC,
	CASE WHEN @sortcolumn = 'order_id' AND @order = 1 THEN Order_Id END DESC,
    CASE WHEN @sortcolumn = 'uid' AND @order = 0 THEN Uid END ASC,
	CASE WHEN @sortcolumn = 'uid' AND @order = 1 THEN Uid END DESC,
	CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,
	CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
    CASE WHEN @sortcolumn = 'total_amount' AND @order = 0 THEN Total_Amount END ASC,
	CASE WHEN @sortcolumn = 'total_amount' AND @order = 1 THEN Total_Amount END DESC,
	CASE WHEN @sortcolumn = 'discount' AND @order = 0 THEN Discount END ASC,
	CASE WHEN @sortcolumn = 'discount' AND @order = 1 THEN Discount END DESC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
	CASE WHEN @sortcolumn = 'total_no_discount' AND @order = 0 THEN Total_No_Discount END ASC,
	CASE WHEN @sortcolumn = 'total_no_discount' AND @order = 1 THEN Total_No_Discount END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
EXEC sp_recompile P_PaginateShopboxBaskets
END

GO

CREATE PROCEDURE [dbo].[P_PaginateOpencart]
	-- Add the parameters for the stored procedure here
	@offset int,
	@customerid int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	OpencartSaleOrder.Id,
	order_id,
	invoice_no,
	invoice_prefix,
	store_id,
	store_name,
	store_url,
	customer_id,
	payment_method,
	comment,
	tracking,
	currency_id,
	currency_code,
	date_added,
	date_modified,
	shipping_total,
	item_total_tax,
	item_total_exclude_tax,
	subtotal,
	total,
	Customer.Name as CustomerName,
	IIF(@customerid = 0, @customerid, OpencartSaleOrder.customer_id) AS CustomerFilter
	FROM OpencartSaleOrder
	LEFT JOIN Customer ON OpencartSaleOrder.customer_id = @customerid) 

	SELECT 
	Records.Id,
	Records.order_id,
	Records.invoice_no,
	Records.invoice_prefix,
	Records.store_id,
	Records.store_name,
	Records.store_url,
	Records.customer_id,
	Records.payment_method,
	Records.comment,
	Records.tracking,
	Records.currency_id,
	Records.currency_code,
	Records.date_added,
	Records.date_modified,
	Records.shipping_total,
	Records.item_total_tax,
	Records.item_total_exclude_tax,
	Records.subtotal,
	Records.total,
	Records.CustomerName,
	count(Id) over() as TotalResult
	FROM Records
	WHERE
	CustomerFilter = @customerid
	AND (
        CustomerName LIKE '%'+@search+'%'
		OR order_id LIKE '%'+@search+'%'
		OR store_name LIKE '%'+@search+'%'
		OR payment_method LIKE '%'+@search+'%'
		OR currency_code LIKE '%'+@search+'%'
		OR shipping_total LIKE '%'+@search+'%'
		OR item_total_tax LIKE '%'+@search+'%'
		OR item_total_exclude_tax LIKE '%'+@search+'%'
		OR subtotal LIKE '%'+@search+'%'
		OR total LIKE '%'+@search+'%'
		OR date_added LIKE '%'+@search+'%'
    )
	ORDER BY
	CASE WHEN @sortcolumn = 'order_id' AND @order = 0 THEN order_id END ASC,
	CASE WHEN @sortcolumn = 'order_id' AND @order = 1 THEN order_id END DESC,
    CASE WHEN @sortcolumn = 'store_name' AND @order = 0 THEN store_name END ASC,
	CASE WHEN @sortcolumn = 'store_name' AND @order = 1 THEN store_name END DESC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
    CASE WHEN @sortcolumn = 'payment_method' AND @order = 0 THEN payment_method END ASC,
	CASE WHEN @sortcolumn = 'payment_method' AND @order = 1 THEN payment_method END DESC,
	CASE WHEN @sortcolumn = 'currency_code' AND @order = 0 THEN currency_code END ASC,
	CASE WHEN @sortcolumn = 'currency_code' AND @order = 1 THEN currency_code END DESC,
    CASE WHEN @sortcolumn = 'shipping_total' AND @order = 0 THEN shipping_total END ASC,
	CASE WHEN @sortcolumn = 'shipping_total' AND @order = 1 THEN shipping_total END DESC,
	CASE WHEN @sortcolumn = 'item_total_tax' AND @order = 0 THEN item_total_tax END ASC,
	CASE WHEN @sortcolumn = 'item_total_tax' AND @order = 1 THEN item_total_tax END DESC,
	CASE WHEN @sortcolumn = 'item_total_exclude_tax' AND @order = 0 THEN item_total_exclude_tax END ASC,
	CASE WHEN @sortcolumn = 'item_total_exclude_tax' AND @order = 1 THEN item_total_exclude_tax END DESC,
	CASE WHEN @sortcolumn = 'subtotal' AND @order = 0 THEN subtotal END ASC,
	CASE WHEN @sortcolumn = 'subtotal' AND @order = 1 THEN subtotal END DESC,
	CASE WHEN @sortcolumn = 'total' AND @order = 0 THEN total END ASC,
	CASE WHEN @sortcolumn = 'total' AND @order = 1 THEN total END DESC,
	CASE WHEN @sortcolumn = 'date_added' AND @order = 0 THEN date_added END ASC,
	CASE WHEN @sortcolumn = 'date_added' AND @order = 1 THEN date_added END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
EXEC sp_recompile P_PaginateOpencart
END