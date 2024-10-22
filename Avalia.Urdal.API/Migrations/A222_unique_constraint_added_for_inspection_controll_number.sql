CREATE UNIQUE NONCLUSTERED INDEX idx_controlnumber_notnull
	ON [Inspection](ControlNumber)
WHERE ControlNumber IS NOT NULL;