DISABLE TRIGGER [T_UpdateEquipmentNextVisit_FromOrderEquipment] ON [dbo].OrderEquipment;
GO

DISABLE TRIGGER [T_UpdateEquipmentLastVisit_FromOrderEquipment] ON [dbo].OrderEquipment;
GO

DISABLE TRIGGER [T_UpdateEquipmentLastVisit_FromOrder] ON [dbo].[Order];
GO

DISABLE TRIGGER [T_UpdateEquipmentNextVisit_FromOrder] ON [dbo].[Order];
GO