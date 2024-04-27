ALTER TABLE EquipmentChecklist
	ADD CircleCount int;

GO

Update EquipmentChecklist SET CircleCount = (select MAX(CircleNo) from EquipmentRefrigerantDetail Where EquipmentId = EquipmentChecklist.Equipment_Id);

GO