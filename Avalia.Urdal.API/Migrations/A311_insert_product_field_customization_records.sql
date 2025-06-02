Alter Table [FieldCustomization] 
	Add IsSection bit,
		SectionId int;

GO

-- Delete from [FieldCustomization] Where Module = 'product'

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'number', 'message.product.number', 1, 1, 1, 1, 'field'),
    ('product', 'name', 'message.customer.name', 2, 1, 1, 1, 'field'),
    ('product', 'shortname', 'message.product.shortName', 3, 1, 1, 0, 'field'),
    ('product', 'type', 'message.product.type', 4, 1, 1, 1, 'field'),
    ('product', 'group_id', 'message.user.group', 5, 1, 1, 1, 'field'),
    
	('product', 'earninggroupid', 'message.products.earningGroup', 6, 1, 1, 0, 'field'),
    ('product', 'categoryid', 'message.settings.category', 7, 1, 1, 0, 'field'),
    ('product', 'barcode', 'message.product.ean', 8, 1, 1, 0, 'field'),
    ('product', 'isactive', 'message.common.isActive', 9, 1, 1, 0, 'field'),
    ('product', 'stockitem', 'message.product.isStockItem', 10, 1, 1, 0, 'field'),
    
	('product', 'isnegativestocknotallowed', 'message.product.negativeStockNotAllowed', 11, 1, 1, 0, 'field'),
    ('product', 'equipment', 'message.layout.equipment', 12, 1, 1, 0, 'field'),
    ('product', 'certificaterequired', 'message.product.certificateReq', 13, 1, 1, 0, 'field'),
    ('product', 'ispackage', 'message.product.isPackage', 14, 1, 1, 0, 'field'),
    ('product', 'operation_type', 'message.products.operation_type', 15, 1, 1, 0, 'field'),

    ('product', 'workflow_id', 'message.layout.workFlow', 16, 1, 1, 0, 'field'),
    ('product', 'proddisplayworkcolumn', 'message.production.prodDisplayIn', 17, 1, 1, 0, 'field'),
    ('product', 'win_prefix', 'message.settings.prefixForwin', 18, 1, 1, 0, 'field'),
    ('product', 'openstructure', 'message.warehouse.openStructure', 19, 1, 1, 0, 'field'),
	('product', 'autoaddtoorder', 'message.product.autoAddToOrder', 20, 1, 1, 0, 'field'),
	('product', 'autoaddordertypes', 'message.order.orderTypes', 21, 1, 1, 0, 'field'),

    ('product', 'synctoshopbox', 'message.product.syncToShopbox', 22, 1, 1, 0, 'field'),
    ('product', 'synctoopencart', 'message.product.syncToOpencart', 23, 1, 1, 0, 'field'),
    ('product', 'setnodiscountandearning', 'message.product.noDiscountAndEarning', 24, 1, 1, 0, 'field');


INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type], [IsSection])
VALUES 
    ('product', 'hoseconfig_section', 'message.product.hoseConfig', 25, 1, 1, 1, 'field', 1);

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type], [SectionId])
VALUES 
    ('product', 'codetype', 'message.product.typeForCode', 26, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1)),
    ('product', 'code', 'message.product.code', 27, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1)),
    ('product', 'dim', 'message.materialSetting.dim', 28, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1)),
    ('product', 'carbonsleeveproductid', 'message.materialSetting.carbonSleeve', 29, 1, 1, 1, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1)),
    ('product', 'stainlesssleeveproductid', 'message.materialSetting.stainlessSleeve', 30, 1, 1, 1, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1)),
    ('product', 'materialid', 'message.materialSetting.selectMaterial', 31, 1, 1, 1, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1)),
    ('product', 'ishosepackage', 'message.products.isHosePackage', 32, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'hoseconfig_section' And IsSection = 1));


GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'supplier_section', 'message.layout.supplier', 32, 1, 1, 0, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type], [IsSection])
VALUES 
    ('product', 'prices_section', 'message.product.prices', 33, 1, 1, 0, 'field', 1);

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type], [SectionId])
VALUES 
    ('product', 'costprice', 'message.product.costPrice', 34, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'grosmargin', 'message.product.grossMargin', 35, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'salesprice', 'message.product.salePriceExVat', 36, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'vatcodeid', 'message.customer.vatId', 37, 1, 1, 1, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),

    ('product', 'salespriceincvat', 'message.product.salePriceIncVat', 38, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'akontovalue', 'message.production.akonto', 39, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'pricevalidfrom', 'message.product.priceValidFrom', 40, 1, 1, 1, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'salesaccountid', 'message.product.salesAccount', 41, 1, 1, 1, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    ('product', 'costaccountid', 'message.product.costAccount', 42, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1)),
    
	('product', 'costaccount2id', 'message.product.costAccount2', 43, 1, 1, 0, 'field', (Select Id From [FieldCustomization] Where [Module] = 'product' AND [FieldName] = 'prices_section' And IsSection = 1));
GO


INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'unitmatrix_section', 'message.product.unit', 44, 1, 1, 0, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'available', 'message.product.availableLabel2', 45, 1, 1, 0, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'warehouselocationsetting_section', 'message.product.defaultLocation', 46, 1, 1, 0, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'provision_section', 'message.product.provision', 47, 1, 1, 0, 'field');
GO


INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'shopify_section', 'message.layout.shopify', 48, 1, 1, 0, 'field');
GO