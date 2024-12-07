ALTER TABLE [EquipmentInspectionDetail]
	Add SummaryMailSentAt Datetime;

INSERT INTO [dbo].[SystemConfiguration_V2]
            ([KeyName] ,[Value])
     VALUES ('Send_Equipment_Inspection_Summary_On_Every_Month', 'false')
GO