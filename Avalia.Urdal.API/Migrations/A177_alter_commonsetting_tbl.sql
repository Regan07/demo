ALTER TABLE [CommonSetting]
	ADD 
		AutoStartChecklist_WhenInspectionOpen bit;
GO

Update [CommonSetting] Set AutoStartChecklist_WhenInspectionOpen = 1;

Go