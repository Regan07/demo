WITH duplicates AS (
  SELECT Id,
         ROW_NUMBER() OVER (ORDER BY Id DESC) AS rn,
         COUNT(*) OVER () AS total
  FROM FieldCustomization
  WHERE Module = 'order' AND FieldName = 'customcomment'
)
DELETE FROM FieldCustomization
WHERE Id IN (
  SELECT Id FROM duplicates WHERE rn = 1 AND total = 2
);