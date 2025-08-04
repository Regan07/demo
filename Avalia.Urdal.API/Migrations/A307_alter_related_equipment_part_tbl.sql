ALTER TABLE [RelatedEquipmentParts]
	ADD ChildEquipmentId int;

GO


ALTER TABLE [EquipmentType]
	ADD CanRelateToEquipment int;

GO

