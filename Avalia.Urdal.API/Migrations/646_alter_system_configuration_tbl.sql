Alter table SystemConfiguration
Add
	LanguageOptions varchar(max)
Go

Update [SystemConfiguration] Set LanguageOptions = '["en", "no"]'
Go