ALTER TABLE [OrderRentalEquipmentProduct]
ALTER COLUMN [PriceExVat] decimal(18, 2) null;

ALTER TABLE [OrderRentalEquipment]
ALTER COLUMN [PriceMonthly] decimal(18, 2) null;

ALTER TABLE [OrderRentalEquipment]
ALTER COLUMN [PriceOneTime] decimal(18, 2) null;

ALTER TABLE [OrderOverview]
ALTER COLUMN [Earning_Percentage] decimal(18, 2) null;

ALTER TABLE [OrderProduct]
ALTER COLUMN [Earning_Percentage] decimal(18, 2) null;

ALTER TABLE [Order]
ALTER COLUMN [Hours_Earning_Percentage] decimal(18, 2) null;

ALTER TABLE [Order]
ALTER COLUMN [SumNotifyPercentage] decimal(18, 2) null;

ALTER TABLE [Order]
ALTER COLUMN [HoursNotifyPercentage] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrderItem]
ALTER COLUMN [price] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrderItem]
ALTER COLUMN [price_exclude_tax] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrderItem]
ALTER COLUMN [total] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrderItem]
ALTER COLUMN [total_exclude_tax] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrderItem]
ALTER COLUMN [total_tax] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrder]
ALTER COLUMN [shipping_total] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrder]
ALTER COLUMN [item_total_tax] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrder]
ALTER COLUMN [item_total_exclude_tax] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrder]
ALTER COLUMN [subtotal] decimal(18, 2) null;

ALTER TABLE [OpencartSaleOrder]
ALTER COLUMN [total] decimal(18, 2) null;

ALTER TABLE [OfferProduct]
ALTER COLUMN [Discount] decimal(18, 2) null;

ALTER TABLE [OfferProduct]
ALTER COLUMN [Earning_Percentage] decimal(18, 2) null;

ALTER TABLE [OfferOrderOverview]
ALTER COLUMN [Earning_Percentage] decimal(18, 2) null;