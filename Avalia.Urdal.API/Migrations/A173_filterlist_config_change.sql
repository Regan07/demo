IF NOT EXISTS (select * from [dbo].[ListConfiguration] where [Module] = 'equipment_filter_list')
	BEGIN
		INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["dueOnfilterModel","fromToDateMenu","ownstatusids","status","plannedfilter","serviceagreement","availableforrental","zipfromto","followupFromToMenu", "lastVisitToMenu", "districtsearchterm","inspectionstatuses","customer_id","building_id","fabricateid","modelid","typeid","category_id","orderequipmentstatusid"]', N'equipment_filter_list')
	END
ELSE 
	BEGIN
		Update [dbo].[ListConfiguration] Set [VisibleColumns] =  N'["dueOnfilterModel","fromToDateMenu","ownstatusids","status","plannedfilter","serviceagreement","availableforrental","zipfromto","followupFromToMenu", "lastVisitToMenu", "districtsearchterm","inspectionstatuses","customer_id","building_id","fabricateid","modelid","typeid","category_id","orderequipmentstatusid"]' where [Module] = 'equipment_filter_list'
	END;