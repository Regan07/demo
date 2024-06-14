ALTER TABLE [Checklist]
DROP COLUMN IsDailyChecklist;

GO


ALTER TABLE [Checklist]
	ADD ShowCompleteActionOnInspection bit;
GO
