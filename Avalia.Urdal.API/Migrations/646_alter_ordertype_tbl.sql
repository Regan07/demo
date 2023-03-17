Alter table [OrderType]
Add
	AvailableOrderTabs varchar(MAX);

GO

UPDATE [dbo].[OrderType] SET AvailableOrderTabs = ('["dashboard","details","hours","overview","invoice","equipments", "facility_address", "checklists","wiki","images","documents","simplelist","earning_discounts","event_report","sms_history", "co_builder"]')
GO