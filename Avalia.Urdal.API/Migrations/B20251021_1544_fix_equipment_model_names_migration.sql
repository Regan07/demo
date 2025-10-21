-- Simple Migration: Update Model Names in EquipmentPaginationView
-- Date: 2025-10-21
-- Fix model names to match fabricate validation logic

UPDATE epv
SET Model_Name = CASE 
    WHEN epv.Fabricate_Id IS NULL OR epv.Fabricate_Id = 0 THEN em.Name
    WHEN em.Fabricate_Id = epv.Fabricate_Id THEN em.Name
    ELSE NULL
END
FROM EquipmentPaginationView epv
LEFT JOIN EquipmentModel em ON epv.Model_Id = em.Id
WHERE epv.Model_Id IS NOT NULL;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);


