-- Migration: Cleanup DefaultMailContent and populate DefaultMailContentTranslation
-- Date: 2025-11-10
-- Description: 
-- Step 1: Cleanup DefaultMailContent - keep only one record per action (Language='no' or empty)
-- Step 2: Populate DefaultMailContentTranslation with all 4 languages (en, no, po, sw)

-- ========================================
-- STEP 1: Cleanup DefaultMailContent table
-- ========================================
-- Keep only one record per action:
-- - If Language='no' exists, keep it and delete others
-- - If Language is empty/null, keep the first one and delete others
-- - Delete all other language variants

PRINT 'Starting cleanup of DefaultMailContent table...';

-- Delete duplicate records, keeping only Language='no' or first record with empty/null Language
WITH CTE_ToKeep AS (
    SELECT 
        Id,
        Action,
        Language,
        ROW_NUMBER() OVER (
            PARTITION BY Action 
            ORDER BY 
                CASE 
                    WHEN Language = 'no' THEN 1 
                    WHEN Language IS NULL OR Language = '' THEN 2 
                    ELSE 3 
                END,
                Id ASC
        ) AS RowNum
    FROM DefaultMailContent
)
DELETE FROM DefaultMailContent
WHERE Id IN (
    SELECT Id 
    FROM CTE_ToKeep 
    WHERE RowNum > 1
);

PRINT 'Cleaned up DefaultMailContent - removed ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + ' duplicate records';

-- Set Language to 'no' for all remaining records where Language is empty or null
UPDATE DefaultMailContent 
SET Language = 'no' 
WHERE Language IS NULL OR Language = '';

PRINT 'Updated remaining records to Language=''no''';

GO

-- ========================================
-- STEP 2: Populate DefaultMailContentTranslation with all languages
-- ========================================
-- Create translations for all 4 languages (en, no, po, sw)
-- Use the Subject and Content from the kept record in DefaultMailContent

PRINT 'Starting population of DefaultMailContentTranslation...';

-- Only populate if table is empty
IF NOT EXISTS (SELECT 1 FROM DefaultMailContentTranslation)
BEGIN
    -- Declare supported languages
    DECLARE @Languages TABLE (Language NVARCHAR(10));
    INSERT INTO @Languages VALUES ('en'), ('no'), ('po'), ('sw');
    
    -- Insert translations for all actions and languages
    INSERT INTO DefaultMailContentTranslation (Action, Language, Subject, Content, ModifiedOn)
    SELECT 
        dmc.Action,
        lang.Language,
        dmc.Subject,
        dmc.Content,
        dmc.ModifiedOn
    FROM DefaultMailContent dmc
    CROSS JOIN @Languages lang
    WHERE dmc.Action IS NOT NULL;
    
    PRINT 'Created ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + ' translation records (4 languages per action)';
END

GO