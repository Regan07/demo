-- Migration: Add Offer Tab Field Customizations
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('offer', 'offertab_details', 'message.customer.details', 1, 1, 1, 0, 'tab'),
    ('offer', 'offertab_earning_and_discounts', 'message.pricesInfo.pricesAndFinance', 2, 1, 1, 0, 'tab'),
    ('offer', 'offertab_products', 'message.order.overview', 3, 1, 1, 0, 'tab'),
    ('offer', 'offertab_equipments', 'message.layout.equipments', 4, 1, 1, 0, 'tab'),
    ('offer', 'offertab_buildings', 'message.facilities.address', 5, 1, 1, 0, 'tab'),
    ('offer', 'offertab_documents', 'message.layout.documents', 6, 1, 1, 0, 'tab'),
    ('offer', 'offertab_checklists', 'message.layout.checklists', 7, 1, 1, 0, 'tab'),
    ('offer', 'offertab_images', 'message.layout.Images', 8, 1, 1, 0, 'tab');
GO


--

-- Migration: Add Order Tab Field Customizations
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('order', 'ordertab_dashboard', 'message.layout.dashboard', 1, 1, 1, 0, 'tab'),
    ('order', 'ordertab_details', 'message.customer.details', 2, 1, 1, 0, 'tab'),
    ('order', 'ordertab_earning_and_discounts', 'message.pricesInfo.pricesAndFinance', 3, 1, 1, 0, 'tab'),
    ('order', 'ordertab_rental', 'message.equipment.rental', 4, 1, 1, 0, 'tab'),
    ('order', 'ordertab_hours', 'message.order.hours', 5, 1, 1, 0, 'tab'),
    ('order', 'ordertab_overview', 'message.order.overview', 6, 1, 1, 0, 'tab'),
    ('order', 'ordertab_invoice', 'message.customer.invoice', 7, 1, 1, 0, 'tab'),
    ('order', 'ordertab_equipments', 'message.layout.equipments', 8, 1, 1, 0, 'tab'),
    ('order', 'ordertab_inspections', 'message.inspectionModule.inspections', 9, 1, 1, 0, 'tab'),
    ('order', 'ordertab_buildings', 'message.facilities.address', 10, 1, 1, 0, 'tab'),
    ('order', 'ordertab_checklists', 'message.subModule.checklists', 11, 1, 1, 0, 'tab'),
    ('order', 'ordertab_wiki', 'message.layout.wiki', 12, 1, 1, 0, 'tab'),
    ('order', 'ordertab_images', 'message.layout.Images', 13, 1, 1, 0, 'tab'),
    ('order', 'ordertab_documents', 'message.layout.documents', 14, 1, 1, 0, 'tab'),
    ('order', 'ordertab_tasks', 'message.common.simplelist', 15, 1, 1, 0, 'tab'),
    ('order', 'ordertab_event_reports', 'message.layout.evenReport', 16, 1, 1, 0, 'tab'),
    ('order', 'ordertab_sms_history', 'message.sms.smsHistory', 17, 1, 1, 0, 'tab'),
    -- ('order', 'ordertab_notes', 'message.lead.notes', 18, 0, 0, 0, 'tab'),
    ('order', 'ordertab_expenses', 'message.layout.expenses', 19, 1, 1, 0, 'tab'),
    ('order', 'ordertab_certificate', 'message.order.certificate', 20, 1, 1, 0, 'tab'),
    ('order', 'ordertab_cobuilder', 'message.common.coBuilder', 21, 1, 1, 0, 'tab');
GO


INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('equipment', 'equipmenttab_dashboard', 'message.layout.dashboard', 1, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_details', 'message.customer.details', 2, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_offers', 'message.common.Offers', 3, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_orders', 'message.common.Orders', 4, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_inspections', 'message.inspectionModule.inspections', 5, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_checklists', 'message.layout.checklists', 6, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_images', 'message.layout.Images', 7, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_documents', 'message.layout.documents', 8, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_tasks', 'message.common.simplelist', 9, 1, 1, 0, 'tab'),
    ('equipment', 'equipmenttab_soslogs', 'message.equipment.trackingSOS', 10, 1, 1, 0, 'tab');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('building', 'buildingtab_details', 'message.common.details', 0, 1, 1, 0, 'tab');

Update [FieldCustomization] Set fieldname = 'buildingtab_earninganddiscount' Where [Module] = 'building' and fieldname = 'tab_earninganddiscount';

Update [FieldCustomization] Set fieldname = 'buildingtab_documents' Where [Module] = 'building' and fieldname = 'tab_documents';

Go


Update [FieldCustomization] Set orderindex = 1 Where [Module] = 'building' and fieldname = 'buildingstab_details';

Update [FieldCustomization] Set orderindex = 2 Where [Module] = 'building' and fieldname = 'buildingtab_earninganddiscount';

Update [FieldCustomization] Set orderindex = 3 Where [Module] = 'building' and fieldname = 'buildingtab_documents';

Go

