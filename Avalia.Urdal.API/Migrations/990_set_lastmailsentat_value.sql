
UPDATE Customer
SET LastMailSentAt = ch.CreatedOn
FROM Customer
JOIN (
    SELECT
        CustomerId,
        MAX(CreatedOn) AS CreatedOn
    FROM
        CustomerHistory
    WHERE
        [Type] = 'MAIL'
        AND CreatedOn IS NOT NULL
    GROUP BY
        CustomerId
) ch ON Customer.Id = ch.CustomerId
WHERE
    Customer.LastMailSentAt IS NULL;
Go	
	
UPDATE [Lead]
SET LastMailSentAt = ld.CreatedOn
FROM [Lead]
JOIN (
    SELECT
        LeadId,
        MAX(CreatedOn) AS CreatedOn
    FROM
        LeadHistory
    WHERE
        [Type] = 'MAIL'
        AND CreatedOn IS NOT NULL
    GROUP BY
        LeadId
) ld ON [Lead].Id = ld.LeadId
WHERE
    [Lead].LastMailSentAt IS NULL;
