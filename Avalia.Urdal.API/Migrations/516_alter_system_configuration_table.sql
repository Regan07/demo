Alter table SystemConfiguration
Add
	ProductViewType varchar(255);
Go

Update SystemConfiguration
	Set ProductViewType = 'advanced_form'
Go