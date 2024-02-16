Alter table [InspectionChecklist]
    Add MachineServiceRadioStatus_Temp int
  Go

Update [InspectionChecklist]
Set MachineServiceRadioStatus_Temp = MachineServiceRadioStatus
Go


Alter Table [InspectionChecklist]
Alter Column MachineServiceRadioStatus varchar(25)
Go

Update [InspectionChecklist]
Set MachineServiceRadioStatus = IIF(MachineServiceRadioStatus_Temp = 2, 'Ja', IIF(MachineServiceRadioStatus_Temp = 1, 'Nei', NULL))
Go

ALTER TABLE [InspectionChecklist]
DROP COLUMN MachineServiceRadioStatus_Temp