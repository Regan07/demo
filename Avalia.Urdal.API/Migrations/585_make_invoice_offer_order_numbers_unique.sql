
CREATE UNIQUE NONCLUSTERED INDEX idx_number_notnull
ON Invoice(Number)
WHERE Number IS NOT NULL;

GO

CREATE UNIQUE NONCLUSTERED INDEX idx_number_notnull
ON Offer(Number)
WHERE Number IS NOT NULL;

GO

CREATE UNIQUE NONCLUSTERED INDEX idx_number_notnull
ON [Order](Number)
WHERE Number IS NOT NULL;

GO