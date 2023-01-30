INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["custom_number","name","phone","email","postcode","city","issupplier","iscustomer","isprivatecustomer","isactive"]', N'crm_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["initial","name","username","mobile","role_name","employee_color","fgasscertified","ongoing_orders","completed_orders","invoiced_orders"]', N'employees_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["customer_name","short_name","address","zip","city","planned_visit","last_visit","comment"]', N'buildings_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["number","name","status_name","customername","description_value","startdate","projectlead_name"]', N'projects_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["serial_number","number","comment","machine","next_visit","last_visit","followup","install_date","fabricate_name","model_name","refrigerant_name","barcode"]', N'internal_equipments_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["title","ordernumber","assignedtoname","duedate","taskstatus"]', N'tasks_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["number","customername","ordercustomername","type_text","order_number","invoice_date","due_date","total_sum","dg_percentage","completion_type","actions"]', N'invoices_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["name","acttil","location","risks"]', N'chemical_list_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["title","user_name","expertisetype_name","description","achieved","expires","notification","hournr"]', N'expertise_list')
GO
INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["OfferNameNumber","status_name","customername","description_value","ordernumber","total_ex_vat","total_incl_vat","startdate"]', N'offers_list')
GO