ALTER TABLE Invoice
add
	[Reminder_Invoice_Date] [datetime] NULL,
	[Reminder_Due_Date] [datetime] NULL,
	[Reminder_Payment_Term] [int] NULL
Go