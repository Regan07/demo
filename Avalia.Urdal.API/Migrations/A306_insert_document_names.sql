ALTER TABLE [DocumentFileName]
	ADD Prefix varchar(50);

GO

INSERT INTO [DocumentFileName] ([DocumentKey], [DocumentName], [Type], [UpdatedBy], [UpdatedOn], [Prefix])
VALUES 
('INVOICE', 'faktura', -1, 1, GETDATE(), '{TenantName} - '),
('CREDITNOTE', 'kreditnota', -2, 1, GETDATE(), '{TenantName} - ')
