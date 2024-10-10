  UPDATE ListConfiguration
SET VisibleColumns = JSON_MODIFY(VisibleColumns, 
    '$[' + CAST((
        SELECT TOP 1 [key] 
        FROM OPENJSON(VisibleColumns) 
        WHERE value = 'next_visit'
    ) AS varchar(10)) + ']', 1)
WHERE Module = 'equipments_list' AND VisibleColumns LIKE '%"next_visit"%' AND VisibleColumns NOT LIKE '%"1"%';

UPDATE ListConfiguration
SET VisibleColumns = JSON_MODIFY(VisibleColumns, 
    '$[' + CAST((
        SELECT TOP 1 [key] 
        FROM OPENJSON(VisibleColumns) 
        WHERE value = 'next_visit'
    ) AS varchar(10)) + ']', 1)
WHERE Module = 'order_equipments_list' AND VisibleColumns LIKE '%"next_visit"%' AND VisibleColumns NOT LIKE '%"1"%';

UPDATE ListConfiguration
SET VisibleColumns = JSON_MODIFY(VisibleColumns, 
    '$[' + CAST((
        SELECT TOP 1 [key] 
        FROM OPENJSON(VisibleColumns) 
        WHERE value = 'next_visit'
    ) AS varchar(10)) + ']', 1)
WHERE Module = 'offer_equipments_list' AND VisibleColumns LIKE '%"next_visit"%' AND VisibleColumns NOT LIKE '%"1"%';

UPDATE ListConfiguration
SET VisibleColumns = JSON_MODIFY(VisibleColumns, 
    '$[' + CAST((
        SELECT TOP 1 [key] 
        FROM OPENJSON(VisibleColumns) 
        WHERE value = 'next_visit'
    ) AS varchar(10)) + ']', 1)
WHERE Module = 'crm_equipments_list' AND VisibleColumns LIKE '%"next_visit"%' AND VisibleColumns NOT LIKE '%"1"%';