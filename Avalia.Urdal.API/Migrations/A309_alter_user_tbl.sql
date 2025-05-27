ALTER TABLE [User]
	ADD SendMonthlyExpenseReport bit,
		LastMonthlyExpenseReportSentAt datetime,
		RecipientsMonthlyExpenseReport varchar(500);

GO
