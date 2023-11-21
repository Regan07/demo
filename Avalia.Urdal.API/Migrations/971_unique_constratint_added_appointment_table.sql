CREATE UNIQUE NONCLUSTERED INDEX idx_outlookeventid_notnull
ON [Appointment](OutlookEventId)
WHERE OutlookEventId IS NOT NULL;
 
GO