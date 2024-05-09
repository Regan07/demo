IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'CalendarMeetingType' AND COLUMN_NAME = 'SyncToOutlook')
BEGIN
    ALTER TABLE CalendarMeetingType
    ADD SyncToOutlook BIT;
END;
