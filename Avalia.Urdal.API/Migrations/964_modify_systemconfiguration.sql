Alter table SystemConfiguration
add
	CustomerFormTemplate varchar(50) --'default','simplified_form','lakkspesialisten'

GO

--update default value
UPDATE SystemConfiguration
SET CustomerFormTemplate = 
    CASE 
        WHEN HasSimplifiedCustomerForm = 1 THEN 'simplified_form'
        ELSE 'default'
    END;