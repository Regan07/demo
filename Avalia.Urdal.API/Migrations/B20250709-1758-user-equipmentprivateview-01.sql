ALTER TABLE [User] ADD EquipmentSaveAsPrivateView BIT NULL;

GO

Update [User] Set EquipmentSaveAsPrivateView = 1;