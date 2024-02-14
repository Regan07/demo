-- First, add the SortOrder column to the table
ALTER TABLE SmsSentTrack
ADD ModuleId int,
	RecordId int;