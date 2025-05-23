INSERT INTO [dbo].[SystemConfiguration_V2]
           ([KeyName]
           ,[Value])
     VALUES
           ('leave_timeteller_empty_and_required_in_checklist', 'false')
GO

Update [SystemConfiguration_V2] Set [KeyName] = 'leave_timeteller_empty_and_required_in_checklist' Where [KeyName] = 'Make_Timeteller_Required_In_Checklist'