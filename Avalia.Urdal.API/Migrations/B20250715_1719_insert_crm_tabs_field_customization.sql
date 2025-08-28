-- Migration: Add CRM Customer Tab Field Customizations
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
   -- ('customer', 'tab_details', 'message.customer.details', 1, 1, 1, 0, 'tab'),
    ('customer', 'tab_earning_and_discounts', 'message.pricesInfo.pricesAndFinance', 2, 1, 1, 0, 'tab'),
    ('customer', 'tab_orders', 'message.common.Orders', 3, 1, 1, 0, 'tab'),
    ('customer', 'tab_overviews', 'message.order.overview', 4, 1, 1, 0, 'tab'),
    ('customer', 'tab_invoices', 'message.customer.invoice', 5, 1, 1, 0, 'tab'),
    ('customer', 'tab_offers', 'message.common.Offers', 6, 1, 1, 0, 'tab'),
    ('customer', 'tab_checklists', 'message.layout.checklists', 7, 1, 1, 0, 'tab'),
    ('customer', 'tab_equipments', 'message.layout.equipments', 8, 1, 1, 0, 'tab'),
    ('customer', 'tab_inspections', 'message.inspectionModule.inspections', 9, 1, 1, 0, 'tab'),
    ('customer', 'tab_documents', 'message.layout.documents', 10, 1, 1, 0, 'tab'),
    ('customer', 'tab_projects', 'message.layout.projects', 11, 1, 1, 0, 'tab'),
    ('customer', 'tab_buildings', 'message.facilities.address', 12, 1, 1, 0, 'tab'),
    ('customer', 'tab_servicecontracts', 'message.layout.servicecontract', 13, 1, 1, 0, 'tab'),
    ('customer', 'tab_tasks', 'message.common.simplelist', 14, 1, 1, 0, 'tab'),
    ('customer', 'tab_smshistory', 'message.sms.smsHistory', 15, 1, 1, 0, 'tab'),
    ('customer', 'tab_appointments', 'message.common.actions', 16, 1, 1, 0, 'tab'),
    ('customer', 'tab_addons', 'message.customer.addons', 17, 1, 1, 0, 'tab'),
    ('customer', 'tab_netprices', 'message.order.netprice', 18, 1, 1, 0, 'tab');
GO