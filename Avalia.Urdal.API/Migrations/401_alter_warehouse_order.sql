Alter table WarehouseOrder
Add
	[SalesReference] [varchar](250) NULL,
	[Confirmed_Date] [date] NULL,
	[Internal_Comments] [varchar](255) NULL,
	[DeliverTo] [int] NULL,
	[DeliveryAddress] [int] NULL,
	[SharedEmailAddress] [varchar](max) NULL,
	[SharedBy] [int] NULL,
	[SharedOn] [datetime] NULL,
	[SupplierContactId] [int] NULL,
	[Labeled] [varchar](255) NULL