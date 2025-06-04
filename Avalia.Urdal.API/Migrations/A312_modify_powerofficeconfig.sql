Alter table InspectionControlType
Add
	IntervalType varchar(50);

Go


Alter table EquipmentInspectionDetail
Add
	IntervalType varchar(50);

Go


Update InspectionControlType Set IntervalType = 'month';


Go

Update EquipmentInspectionDetail Set IntervalType = 'month';