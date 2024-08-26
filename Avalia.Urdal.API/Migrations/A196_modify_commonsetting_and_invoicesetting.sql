Alter table CommonSetting
Add
	Financial_Payment_Identifier_English [varchar](80),
	Financial_Payment_Identifier_International_English varchar(80),
	Financial_Institution_Branch_English varchar(80),
	Swift_English varchar(50);
GO

Alter table InvoiceSetting
Add	
	From_Email_English varchar(255),
	Sender_Name_English varchar(255),
	Mail_Subject_English varchar(255)

GO

--migrate for commonsetting and invoicesetting
Update CommonSetting Set Financial_Payment_Identifier_English = Financial_Payment_Identifier
Update CommonSetting Set Financial_Payment_Identifier_International_English = Financial_Payment_Identifier_International
Update CommonSetting Set Financial_Institution_Branch_English = Financial_Institution_Branch
Update CommonSetting Set Swift_English = Swift

GO

Update InvoiceSetting Set From_Email_English= From_Email
Update InvoiceSetting Set Sender_Name_English= Sender_Name
Update InvoiceSetting Set Mail_Subject_English= Mail_Subject

GO