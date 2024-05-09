IF OBJECT_ID('tempdb..#TempTranslations') IS NOT NULL
    DROP TABLE #TempTranslations;
   
-- Create a temporary table to store translations
CREATE TABLE #TempTranslations (
	[SectionKey] NVARCHAR(100),
  [Key] NVARCHAR(100),
  [En_Value] NVARCHAR(MAX),
  [No_Value] NVARCHAR(MAX),
  [Po_Value] NVARCHAR(MAX),
  [Sw_Value] NVARCHAR(MAX)
);
-- Equipment section
-- Insert values into the temporary table
INSERT INTO #TempTranslations ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
VALUES 
    (N'inspection', N'inspectionStatus', N'Inspection status', N'Status', N'Inspection status', N'Inspection status'),
    (N'invoice', N'history', N'History', N'Historikk', N'History', N'History'),
    (N'products', N'priceHistory', N'Price history', N'Prishistorikk', N'Price history', N'Price history'),
    (N'common', N'skillView', N'Skill view', N'Kompetansevisning', N'Skill view', N'Skill view'),
    (N'rental', N'skipHolidays', N'Skip holidays', N'Uten helligdager', N'Skip holidays', N'Skip holidays'),
    (N'rental', N'skipWeekEnds', N'Skip weekends', N'Uten helg', N'Skip weekends', N'Skip weekends'),
    (N'sms', N'smsHistory', N'Sms History', N'SMS historikk', N'Sms History', N'Sms History');

-- Final script to insert or update values
SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[Translation] AS Target
USING #TempTranslations AS Source
ON Target.[SectionKey] = Source.[SectionKey] AND Target.[Key] = Source.[Key]
WHEN MATCHED THEN
    UPDATE SET
        [No_Value] = CASE WHEN Target.[No_Value] = Source.[En_Value] THEN Source.[No_Value] ELSE Target.[No_Value] END
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (Source.[SectionKey], Source.[Key], Source.[En_Value], Source.[No_Value], Source.[Po_Value], Source.[Sw_Value]);

-- Drop the temporary table
DROP TABLE #TempTranslations;


