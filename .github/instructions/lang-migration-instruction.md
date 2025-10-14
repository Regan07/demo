   # Language Migration Instructions

## How to Add a Language Migration

When there is a request for language migrations, follow these steps:

1. **Create a new file** in the `LanguageMigrations` folder.
2. **Name the file** get current timestamp and use the format:
   `YYYYMMDD_HHMMSS_description.sql`
   Example: `20250711_153000_add_availablePackingBatches.sql`
3. **Prepare your migration script** in the following format:

    ```sql
    IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'availablePackingBatches')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
        VALUES (N'overview', N'availablePackingBatches', N'Available packing batches', N'Available packing batches', N'Available packing batches', N'Available packing batches')
    END;
    ```

4. **Required Information from Users:**
    - `SectionKey` (e.g., `overview`)
    - English word/statement (`En_Value`)
    - If `No_Value` (Norwegian) is not provided, use the same value as `En_Value`.
    - If multiple words/statements are provided, use the same `SectionKey` and **generate the `Key` yourself** based on the English statement (e.g., convert to camelCase or snake_case, remove special characters).

5. **If any required information is missing, ask the user to provide it before proceeding.**

6. **For multiple entries:**
   Generate a separate `IF NOT EXISTS ... INSERT ...` block for each word/statement, using the same `SectionKey` and a generated `Key` for each.

7. **Commit and push** the new migration file to source control.

> **Note:**
> - Each migration should be in a separate file.
> - Use a clear and concise description in the filename.
> - Always check for existence before inserting new translations.
> - Keys you generate must be valid variable names (e.g., no spaces or special characters).