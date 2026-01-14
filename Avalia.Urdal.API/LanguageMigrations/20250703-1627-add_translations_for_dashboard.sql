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

-- Insert values into the temporary table
INSERT INTO #TempTranslations ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
VALUES 
    (N'order', N'addoncost', N'Addoncost', N'Tilleggskostnad', N'Addoncost', N'Addoncost'),
    (N'order', N'invoicedpercent', N'Invoiced pst', N'Andel fakturert', N'Invoiced pst', N'Invoiced pst'),
    (N'order', N'invoiceablehours', N'Invoiceable hours', N'Fakturatimer', N'Invoiceable hours', N'Invoiceable hours');

-- MERGE statement
MERGE INTO [dbo].[Translation] AS Target
USING #TempTranslations AS Source
ON 
    Target.[SectionKey] = Source.[SectionKey] COLLATE SQL_Latin1_General_CP1_CI_AS AND
    Target.[Key] = Source.[Key] COLLATE SQL_Latin1_General_CP1_CI_AS
WHEN MATCHED THEN
    UPDATE SET
        [No_Value] = CASE 
            WHEN Target.[No_Value] COLLATE SQL_Latin1_General_CP1_CI_AS = Source.[En_Value] COLLATE SQL_Latin1_General_CP1_CI_AS 
                THEN Source.[No_Value] 
            ELSE Target.[No_Value] 
        END
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (Source.[SectionKey], Source.[Key], Source.[En_Value], Source.[No_Value], Source.[Po_Value], Source.[Sw_Value]);
-- Clean up the temporary table
DROP TABLE #TempTranslations;
