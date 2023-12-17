Alter table LeadHistory
	Alter COLUMN [Type] varchar(25)
Go

-- Set For existing records
Update LeadHistory 
	Set Type = 'status_changed'
Where Comments = 'Updated!'
Go
