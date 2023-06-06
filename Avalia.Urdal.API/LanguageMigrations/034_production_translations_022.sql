IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'status')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'status', N'Status', N'Status', N'Status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stocks' AND [Key] = 'orderNumber')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'stocks', N'orderNumber', N'Order Number', N'Ordrenr', N'Order Number')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'product')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'product', N'Product', N'Produkt', N'Product')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'startDate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'startDate', N'Start date', N'Start dato', N'Start date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'endDate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'endDate', N'End date', N'Slutt dato', N'End date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stocks' AND [Key] = 'delivery')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'stocks', N'delivery', N'Delivery', N'Levering', N'Delivery')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'started')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'started', N'Started', N'Started', N'Started')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'orderedqty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'orderedqty', N'Ordered', N'Bestilt', N'Ordered')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'producedqty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'producedqty', N'Produced', N'Fullført', N'Produced')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'makingqty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'makingqty', N'In prod.', N'I prod.', N'In prod.')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'status')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'customer', N'status', N'Status', N'Status', N'Status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'actions')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'actions', N'Actions', N'Handlinger', N'Actions')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'deleteSuccess')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'deleteSuccess', N'Deleted successfully !', N'Slettet', N'Deleted successfully !')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'normal')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'normal', N'Normal', N'Normal', N'Normal')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'high')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'high', N'High', N'Høy', N'High')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'low')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'low', N'Low', N'Lav', N'Low')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'draft')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'draft', N'Draft', N'Kladd', N'Draft')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'inProgress')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'inProgress', N'In Progress', N'Pågår', N'In Progress')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'completed')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'completed', N'Completed', N'Fullført', N'Completed')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'new')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'new', N'New', N'Ny', N'New')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'search')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'search', N'Search', N'Søk', N'Search')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'changeConfirm')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'changeConfirm', N'Confirm Change?', N'Bekreft endring?', N'Confirm Change?')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'wishToContinue')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'wishToContinue', N'If year is changed, the WIN will be generated with that model. Do you wish to continue?', N'Hvis modelår er endret vil alle nye win generert med den nye modellen. Vil du fortsette?', N'If year is changed, the WIN will be generated with that model. Do you wish to continue?')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'yes')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'yes', N'Yes', N'Ja', N'Yes')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'no')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'no', N'No', N'Nei', N'No')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'productionStatus')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'productionStatus', N'Production status', N'Produksjonsstatus', N'Production status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'number')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'number', N'Number', N'Nummer', N'Number')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'name')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'name', N'Product name', N'Vareslag', N'Product name')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'qty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'qty', N'Qty', N'Stk', N'Qty')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'date')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'date', N'Date', N'Dato', N'Date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'prod_status')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'prod_status', N'Prod Status', N'Prod Status', N'Prod Status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'user')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'orders', N'user', N'User', N'Bruker', N'User')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'order')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'order', N'Order', N'Ordre', N'Order')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'inProduction')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'inProduction', N'In production', N'I produksjon', N'In production')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'byProduct')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'byProduct', N'By Product', N'Etter produkt', N'By Product')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'archived')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'archived', N'Archived', N'Arkivert', N'Archived')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'number')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'number', N'Number', N'Nummer', N'Number')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'orderStatus')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'orderStatus', N'Order status', N'Order status', N'Order status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'productName')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'warehouse', N'productName', N'Product name', N'Produkt navn', N'Product name')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'productStatus')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'productStatus', N'Product status', N'Product status', N'Product status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'orderDate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'orders', N'orderDate', N'Order date', N'Ordredato', N'Order date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'priority')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'customer', N'priority', N'Priority', N'Prioritet', N'Priority')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveryDate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'deliveryDate', N'Delivery date', N'Leveringsdato', N'Delivery date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'name')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'customer', N'name', N'Name', N'Navn', N'Name')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'unit')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'unit', N'Unit', N'Enhet', N'Unit')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'volume')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'volume', N'Volume', N'Mengde', N'Volume')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'produced')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'produced', N'Produced', N'Ferdig', N'Produced')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'finished')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'finished', N'Finished', N'Fullført', N'Finished')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'rest')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'rest', N'Rest', N'Rest', N'Rest')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'extradit')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'extradit', N'Extradit', N'Utlever', N'Extradit')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'rack_name')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'rack_name', N'Rack name', N'Reol', N'Rack name')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'shelf_name')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'shelf_name', N'Shelf name', N'Hylle', N'Shelf name')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'plan_measures')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'plan_measures', N'Plan measures', N'Planmål', N'Plan measures')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'forging_measures')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'forging_measures', N'Forging measures', N'Smimål', N'Forging measures')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'order_measures')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'order_measures', N'Order measures', N'Best. Mål', N'Order measures')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'plan_weight')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'plan_weight', N'Plan weight', N'Planvekt', N'Plan weight')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'forging_weight')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'forging_weight', N'Forging weight', N'Smivekt', N'Forging weight')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'weightForPresse')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'weightForPresse', N'Vekt for presse', N'Vekt for presse', N'Vekt for presse')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'qtyStampedOut')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'qtyStampedOut', N'Ant.presset', N'Ant.presset', N'Ant.presset')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'finalWeight')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'finalWeight', N'Ferdigvekt', N'Ferdigvekt', N'Ferdigvekt')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'restVolume')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'restVolume', N'Avgang', N'Avgang', N'Avgang')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'weightPerPiece')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'weightPerPiece', N'Vekt per stykk', N'Vekt per stykk', N'Vekt per stykk')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'nr')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'nr', N'Nr', N'Nr', N'Nr')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'delivery')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'customer', N'delivery', N'Delivery', N'Levering', N'Delivery')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'ordered')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'ordered', N'Ordered', N'Bestilt', N'Ordered')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'close')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'close', N'Close', N'Lukk', N'Close')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'comments')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'comments', N'Comments', N'Kommentarer', N'Comments')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'updateChecklist')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'checklist', N'updateChecklist', N'Update checklist', N'Update checklist', N'Update checklist')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'addChecklist')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'checklist', N'addChecklist', N'Add checklist', N'Add checklist', N'Add checklist')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'update')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'update', N'Update', N'Oppdater', N'Update')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'save')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'save', N'Save', N'Lagre', N'Save')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updateAndClose')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'updateAndClose', N'Update & Close', N'Oppdater og lukk', N'Update & Close')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'createProduction')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'createProduction', N'Create Production Order', N'Ny produksjonsordre', N'Create Production Order')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'updateProduction')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'updateProduction', N'Update Production Order', N'Oppdater produksjonsordre', N'Update Production Order')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'orderDate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'whOrder', N'orderDate', N'Order date', N'Bestillingsdato', N'Order date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stocks' AND [Key] = 'endDate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'stocks', N'endDate', N'End Date', N'Slutt dato', N'End Date')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'priority')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'priority', N'Priority', N'Prioritet', N'Priority')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'salesOrder')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'salesOrder', N'Sales order', N'Salgsordre', N'Sales order')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'checkAvailability')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'checkAvailability', N'Check availability', N'Sjekk tilgjengelighet', N'Check availability')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'products')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'products', N'Products', N'Produkter', N'Products')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'printLbl')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'printLbl', N'Print label', N'Skriv ut etikket', N'Print label')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'product')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'warehouse', N'product', N'Product', N'Produkt', N'Product')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'production_status')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'production_status', N'Production Status', N'Produksjonsstatus', N'Production Status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'view_history')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'view_history', N'View History', N'Vis historikk', N'View History')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'searchForProduct')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'orders', N'searchForProduct', N'Search for product...', N'Søk etter produkt...', N'Search for product...')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'planning')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'planning', N'Planning', N'Planlagt', N'Planning')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addNew')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'addNew', N'Add new', N'Legg til', N'Add new')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'create')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'create', N'Create', N'Opprett', N'Create')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'backToList')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'backToList', N'Back To List', N'Tilbake til listen', N'Back To List')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'startProduction')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'startProduction', N'Start Production', N'Start produksjon', N'Start Production')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'current_value')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'current_value', N'Current value for {product} is {count}', N'Nåværende antall for {product} er {count}', N'Current value for {product} is {count}')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'startProductionOf')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'startProductionOf', N'Start Production Of', N'Antall å produsere', N'Start Production Of')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'win')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'win', N'WIN', N'WIN', N'WIN')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'history_products')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'history_products', N'History On Products', N'Produksjonshistorikk', N'History On Products')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'taken_from_stock')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'taken_from_stock', N'Taken from stock', N'Taken from stock', N'Taken from stock')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'returned_to_stock')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'returned_to_stock', N'Returned to stock', N'Returnert til lager', N'Returned to stock')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'no_records')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'no_records', N'No Records Found!', N'Ingen resultater funnet!', N'No Records Found!')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'completeProduction')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'completeProduction', N'Complete Production', N'Fullfør arbeidsoppgave', N'Complete Production')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'returnProductTitle')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'returnProductTitle', N'Raw material take out and return', N'Forbruksmateriell (forbruk og retur)', N'Raw material take out and return')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'bProduct')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'bProduct', N'B-product', N'B-product', N'B-product')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'waste')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'waste', N'Waste', N'Kast', N'Waste')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'newProductionStatus')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'newProductionStatus', N'New production status', N'Ny produksjonsstatus', N'New production status')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'warehouse')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'warehouse', N'Warehouse', N'Lager', N'Warehouse')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'select')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'select', N'Select', N'Velg', N'Select')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'warehouseLocations')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'warehouseLocations', N'Warehouse locations', N'Lagerlokasjon', N'Warehouse locations')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'batchNumber')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'batchNumber', N'Batch Number', N'Batchnummer', N'Batch Number')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'rawMaterials')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'rawMaterials', N'Raw materials', N'Materiell', N'Raw materials')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'takeOut')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'takeOut', N'Take out', N'Uttak fra lager', N'Take out')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'unit')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'unit', N'Unit', N'Enhet', N'Unit')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stocks' AND [Key] = 'location')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'stocks', N'location', N'Location', N'Lokasjon', N'Location')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'return')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'return', N'Return', N'Returneres til lager', N'Return')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'retQty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'retQty', N'Ret.qty', N'Antall', N'Ret.qty')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'complete')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'complete', N'Complete', N'Ferdig', N'Complete')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'warning')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'warning', N'Warning', N'Varsel!', N'Warning')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'changes_saved')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'changes_saved', N'You haven"t saved your changes', N'Endringene er ikke lagret', N'You haven"t saved your changes')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'are_you_navigate')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'are_you_navigate', N'Are you sure want to navigate ?', N'Vil du navigere bort?', N'Are you sure want to navigate ?')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'wishToContinue')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'wishToContinue', N'The product will be marked as B-product. Only admin user can change the status. Comment is mandatory. Do you want to continue?', N'Vare vil bli endret til B-vare. Bare admin bruker kan endre dette tilbake. Vil du fortsette?', N'The product will be marked as B-product. Only admin user can change the status. Comment is mandatory. Do you want to continue?')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'bom')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'bom', N'BOM', N'BOM', N'BOM')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'checklists')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'checklists', N'Checklists', N'Checklists', N'Checklists')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'validationIssue')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'validationIssue', N'Please check the required fields!', N'Vennligst sjekk de obligatoriske feltene!', N'Please check the required fields!')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'validMessage')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'validMessage', N'Must be Valid', N'Er ugyldig', N'Must be Valid')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'quantity_exceeds')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'quantity_exceeds', N'Quantiy Exceeds', N'Antall overskrider', N'Quantiy Exceeds')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'date_valid')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'date_valid', N'Date validation failed !', N'Dato validerer ikke !', N'Date validation failed !')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'qty_exceeds')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'qty_exceeds', N'Quantity exceeds !', N'Tallet er for høyt !', N'Quantity exceeds !')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'requiredQty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'requiredQty', N'Required Qty', N'Behov', N'Required Qty')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'availableQty')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'availableQty', N'Available Qty', N'Tilgjengelig', N'Available Qty')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'created_success')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'created_success', N'Created Successfully !', N'Opprettet ny !', N'Created Successfully !')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'action_sucess')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'action_sucess', N'Action performed successfully !', N'Vellykket handling !', N'Action performed successfully !')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'no_history_found')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'no_history_found', N'No history found for this record', N'Ingen historikk funnet', N'No history found for this record')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'productExists')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'productExists', N'Product alreadt exists!', N'Produkt eksisterer allerede !', N'Product alreadt exists!')
 END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'uploadedSuccess')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'uploadedSuccess', N'Uploaded successfully !', N'Lastet opp!', N'Uploaded successfully !')
 END; 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'uploadedSuccess')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'uploadedSuccess', N'Uploaded successfully !', N'Lastet opp!', N'Uploaded successfully !')
 END; 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'add_workOrderColumns')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'add_workOrderColumns', N'Add workorder columns', N'Add workorder columns', N'Add workorder columns')
 END;

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'update_workOrderColumns')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'update_workOrderColumns', N'Update workorder columns', N'Update workorder columns', N'Update workorder columns')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'add_workflowStates')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'add_workflowStates', N'Add workflow states', N'Add workflow states', N'Add workflow states')
 END;

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'update_workflowStates')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'update_workflowStates', N'Update workflow states', N'Update workflow states', N'Update workflow states')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'states')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'states', N'States', N'Statuser', N'States')
 END;

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'is_generate_win')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'is_generate_win', N'Is Generate WIN', N'Is Generate WIN', N'Is Generate WIN')
 END;

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'generateWin')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'generateWin', N'Generate WIN', N'Generate WIN', N'Generate WIN')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'selected_workflowList')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'selected_workflowList', N'Selected Workflow States', N'Selected Workflow States', N'Selected Workflow States')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'available_workflowList')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'available_workflowList', N'Available Workflow States', N'Available Workflow States', N'Available Workflow States')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'addMeetingType')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'addMeetingType', N'Add meeting type', N'Add meeting type', N'Add meeting type')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'updateMeetingType')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'updateMeetingType', N'Update meeting type', N'Update meeting type', N'Update meeting type')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'addMeetingStatus')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'addMeetingStatus', N'Add meeting status', N'Add meeting status', N'Add meeting status')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'updateMeetingStatus')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'updateMeetingStatus', N'Update meeting status', N'Update meeting status', N'Update meeting status')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'operation_type')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'products', N'operation_type', N'Operation Type', N'Operasjon', N'Operation Type')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'workFlow')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'workFlow', N'Product Workflow', N'Arbeidsflyt', N'Product Workflow')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'WorkFlowStates')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'WorkFlowStates', N'Workflow States', N'Workflow States', N'Workflow States')
 END;
 
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'prefixForwin')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'prefixForwin', N'Prefix for WIN', N'Prefix for WIN', N'Prefix for WIN')
 END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'copyWin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'copyWin', N'Copy WIN', N'Kopier WIN', N'Copy WIN')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'hasLabelPrintingOnProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'hasLabelPrintingOnProduct', N'Has label printing on product?', N'Has label printing on product?', N'Has label printing on product?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'akonto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'akonto', N'Akonto exc.VAT', N'Akonto u/MVA', N'Akonto exc.VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'prodDisplayIn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'prodDisplayIn', N'Prod. display in', N'Prod. display in', N'Prod. display in')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'availableForChecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'availableForChecklist', N'Available for checklist', N'Available for checklist', N'Available for checklist')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'akontoCalculationFromSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'akontoCalculationFromSettings', N'The value will be used in Akonto calculations if activated in settings.', N'The value will be used in Akonto calculations if activated in settings.', N'The value will be used in Akonto calculations if activated in settings.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'akonto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'product', N'akonto', N'Akonto', N'Akonto', N'Akonto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'paid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'invoice', N'paid', N'Paid', N'Paid', N'Paid')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'unpaid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'invoice', N'unpaid', N'Unpaid', N'Unpaid', N'Unpaid')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'regPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'invoice', N'regPayment', N'Reg. Payments', N'Reg. betaling', N'Reg. Payments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'workflow' AND [Key] = 'isFirstStep')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'workflow', N'isFirstStep', N'Is first step', N'Is first step', N'Is first step')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'workflow' AND [Key] = 'isLastStep')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'workflow', N'isLastStep', N'Is last step', N'Is last step', N'Is last step')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'unableToDelete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'unableToDelete', N'Unable to delete', N'Unable to delete', N'Unable to delete')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'productionOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'productionOrder', N'Production order', N'Production order', N'Production order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'createProdOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'createProdOrder', N'New production order', N'New production order', N'New production order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'nameType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'nameType', N'Name/Type', N'Navn/Type', N'Name/Type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'mobileEndDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'mobileEndDate', N'Mobile/Enddate', N'Mobil/Ferdig', N'Mobile/Enddate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'appointmentDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'appointmentDate', N'Appoint. Date', N'Prøvedatoer', N'Appoint. Date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'clickHere')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'clickHere', N'Click here', N'Trykk her', N'Trykk her')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'internal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'internal', N'Internal', N'Internal', N'Internal')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'addPackage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'productionOrder', N'addPackage', N'Add package', N'Add package', N'Add package')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'contents')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'warehouse', N'contents', N'Add contents', N'Legg til innhold', N'Add contents')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'addPackageOrContent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'warehouse', N'addPackageOrContent', N'Would you like to add Package or its contents?', N'Would you like to add Package or its contents?', N'Would you like to add Package or its contents?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'newAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'appointment', N'newAppointment', N'New appointment', N'New appointment', N'New appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'updateAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'appointment', N'updateAppointment', N'Update appointment', N'Update appointment', N'Update appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'remindAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'appointment', N'remindAppointment', N'Remind appointment', N'Remind appointment', N'Remind appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'appointments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'appointments', N'Appointments', N'Appointments', N'Appointments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'contactMadeOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'appointment', N'contactMadeOn', N'Contact made on', N'Contact made on', N'Contact made on')
END;