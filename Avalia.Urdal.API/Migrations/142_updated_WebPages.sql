GO
ALTER TABLE WebPage ALTER COLUMN Name_EN nvarchar(200);
GO
ALTER TABLE WebPage ALTER COLUMN Name_NO nvarchar(200);
GO
update WebPage set Name_NO=N'Timehåndtering' where [Path]='/timer' and  Is_Setting_Page=0