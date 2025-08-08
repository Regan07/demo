When asked to write language migration, follow this template:
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'defaultCustomerType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'defaultCustomerType', N'Default customer type', N'Default customer type')
END;
here the SectionKey, Key and English word/statement must be provided by the users, pls ask for it if they miss to give any and then proceed to build the query. If Norwegian (No_value) is specifically given then consider that to set for No_value, if not set the same En_value on No_Value as well. And importantly, sometimes users can specify multiple words at once, in that case consider the same sectionkey and generate the key yourself based on the word/statement given, the key you geneate yourself must be a valid variable btw.
And add a new file under Avalia.Urdal.API/LanguageMigration folder, use the next incremental number for naming the migration, sample 072_tripletex_config.sql, so next file must start with 073_{suggest name based on the translation context}.sql