Alter table SystemConfiguration
Add
	EnabledModules varchar(MAX)
Go

Update SystemConfiguration
Set EnabledModules = 
    CASE 
        WHEN HasProjectModule = 1 THEN '["orders","offers","projects","invoice","expenses","warehouse","timer"]'
        ELSE '["orders","offers","invoice","expenses","warehouse","timer"]'
    END

Go