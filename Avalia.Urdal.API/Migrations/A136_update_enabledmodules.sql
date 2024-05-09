Update SystemConfiguration
Set EnabledModules = 
    CASE 
        WHEN HasProjectModule = 1 THEN '["orders","offers","projects","invoice","expenses","warehouse","timer", "leads", "rental"]'
        ELSE '["orders","offers","invoice","expenses","warehouse","timer", "leads", "rental"]'
    END

Go