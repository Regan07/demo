CREATE TABLE [dbo].[FieldCustomization](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Module] [varchar](255),
	[FieldName] [varchar](255),
	[Label] [varchar](255),
	[OrderIndex] [int],
	[IsVisible] BIT,
 CONSTRAINT [PK_FieldCustomization] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible])
VALUES 
    ('order', 'name', 'message.common.orderName', 1, 1),
    ('order', 'customerid', 'message.order.customer', 2, 1),
    ('order', 'contact_id', 'message.order.contactName', 3, 1),
	('order', 'contactphone', 'message.customer.contactPhone', 4, 1),
	('order', 'deliveryaddress', 'message.order.customerAddress', 5, 1),
	('order', 'your_reference', 'message.invoice.yourReference', 6, 1),
	('order', 'projectlead_id','message.invoice.yourReference', 7, 1),
	('order', 'type_id', 'message.common.type', 8, 1),
	('order', 'startdate', 'message.order.startDate', 9, 1),
	('order', 'enddate', 'message.order.endDate', 10, 1),
	('order', 'startat', 'message.equipment.from', 11, 1),
	('order', 'endat', 'message.equipment.till', 12, 1),
	('order', 'status','message.common.status', 13, 1),
	('order', 'invoiceto', 'message.customer.invoiceTo', 14, 1),
	('order', 'payment_term', 'message.order.paymentTerm', 15, 1),
	('order', 'rentalinvoiceperiod', 'message.equipment.rentalInvoicePeriod', 16, 1),
	('order', 'paymentmethod', 'message.customer.paymentMethod', 17, 1),
	('order', 'checklistdefaultid', 'message.layout.checklistDefaults', 18, 1),
    ('order', 'projectaddressid', 'message.order.projectAddress', 19, 1),
	('order', 'project_id', 'message.layout.project', 20, 1),
	('order', 'main_order_id', 'message.common.mainProject', 21, 1),
	('order', 'customerphone', 'message.customer.phone', 22, 1),
	('order', 'customeremail', 'message.customer.customerEmail',23, 1),
	('order', 'invoicereference', 'message.invoice.reference',24, 1),
	('order', 'boligmappa_number', 'message.integration.boligmappaProperty', 25, 1),
	('order', 'category_id', 'message.products.category', 26, 1),
	('order', 'bank_guarantee_date', 'message.order.bankguarantee', 27, 1),
	('order', 'orderdate', 'message.report.orderDate', 28, 1),
	('order', 'deliverytime', 'message.order.deliveryTime', 29, 1),
	('order', 'standard_id', 'message.layout.standard', 30, 1),
	('order', 'powerofficedepartmentcodeid', 'message.integration.powerOfficeDepartment', 31, 1),
	('order', 'equipmentnumber', 'message.common.equipmentNumber',32, 1),
	('order', 'equipmentpnr', 'message.equipment.pnr' ,33, 1),
	('order', 'deliveryterm', 'message.order.deliveryTerm', 34, 1),
	('order', 'building_id', 'message.facilities.address', 35, 1),
	('order', 'equipment_id', 'message.equipment.selectEquipment', 36, 1),
	('order', 'userid', 'message.common.responsible' ,37, 1),
	('order', 'state', 'message.order.userStatus', 38, 1),
	('order', 'participant', 'message.order.participants', 39, 1),
	('order', 'description', 'message.invoice.description', 40, 1),
	('order', 'tasks_performed', 'message.order.tasksPerformed', 41, 1),
	('order', 'internal_comments', 'message.order.internalComments', 42, 1),
	('order', 'admincomments', 'message.common.adminComments', 43, 1);
