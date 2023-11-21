CREATE UNIQUE NONCLUSTERED INDEX idx_outlookeventid_notnull
ON [AppointmentOccurrence](OutlookEventId)
WHERE OutlookEventId IS NOT NULL;
GO