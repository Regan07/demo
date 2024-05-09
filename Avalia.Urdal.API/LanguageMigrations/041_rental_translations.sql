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
  (N'rentalReport', N'dayTotalPrice', N'Day total price ex VAT', N'Totalt dagsleie eks. MVA', N'Day total price ex VAT', N'Day total price ex VAT'),
  (N'rentalReport', N'monthlyTotalPrice', N'Monthly total price ex VAT', N'Totalt månedsleie eks. MVA', N'Monthly total price ex VAT', N'Monthly total price ex VAT'),
  (N'rentalReport', N'oneTimeTotalPrice', N'One time total price ex VAT', N'Engangspris eks. MVA', N'One time total price ex VAT', N'One time total price ex VAT'),
  (N'rentalReport', N'weeklyTotalPrice', N'Weekly total price ex VAT', N'Totalt ukesleie eks. MVA', N'Weekly total price ex VAT', N'Weekly total price ex VAT'),
  (N'order', N'deliveryTime',
    N'Delivery time',
    N'Leveringstid',
    N'Delivery time',
    N'Delivery time'
  ),
  (N'order', N'deliveryTerm', N'Delivery term', N'Leveringsbetingelser', N'Delivery term', N'Delivery term')  ;

-- Final script to insert or update values
SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[Translation] AS Target
USING #TempTranslations AS Source
ON Target.[SectionKey] = Source.[SectionKey] AND Target.[Key] = Source.[Key]
WHEN MATCHED THEN
    UPDATE SET
        [No_Value] = CASE WHEN Target.[No_Value] = Source.[En_Value] THEN Source.[No_Value] ELSE Target.[No_Value] END,
        [Po_Value] = CASE WHEN Target.[Po_Value] IS NULL THEN Source.[En_Value] ELSE Target.[Po_Value] END,
        [Sw_Value] = CASE WHEN Target.[Sw_Value] IS NULL THEN Source.[En_Value] ELSE Target.[Sw_Value] END
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (Source.[SectionKey], Source.[Key], Source.[En_Value], Source.[No_Value], Source.[Po_Value], Source.[Sw_Value]);

-- Drop the temporary table
DROP TABLE #TempTranslations;


-- UPDATE existing translations even if they have norwegian translations. Like corrections
UPDATE [dbo].[Translation] SET [No_Value] = N'Leveringsadresse' WHERE [SectionKey] = 'order' AND [Key] = 'deliveryAddress' AND [No_Value] = 'Leverings adresse';
