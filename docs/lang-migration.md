# Language Migration Instructions

When asked to write language migration, follow this template:

```sql
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withFixedPriceLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'withFixedPriceLine', N'Fixed price lines', N'Fixed price lines', N'Fixed price lines', N'Fixed price lines')
END;
```

## Requirements

The following information must be provided by users:
- **SectionKey**: The section/module the translation belongs to (e.g., 'order', 'customer', 'inventory')
- **Key**: The unique identifier for the translation
- **English word/statement**: The English text to be translated

## Rules

1. **SectionKey and Key**: Must be provided by users. Ask for them if missing before proceeding.

2. **Norwegian (No_Value)**: 
   - If specifically provided, use the given Norwegian translation
   - If not provided, set the same value as En_Value

3. **Multiple words**: 
   - When users specify multiple words at once, use the same SectionKey
   - Generate the Key yourself based on the word/statement given
   - **Important**: The generated key must be a valid variable name (camelCase, no spaces or special characters)

4. **File naming**: 
   - Add new files under `Avalia.Urdal.API/LanguageMigration` folder
   - Use current timestamp for naming the migration file
   - Format: `YYYYMMDD_HHMMSS_description.sql`

5. **Default values**:
   - Po_Value (Polish) and Sw_Value (Swedish) typically default to the same as En_Value unless specifically provided

## Example

For a translation request:
- SectionKey: 'inventory'
- English: 'Enough stock for packing'
- Norwegian: 'Nok beholdning for plukk'

The generated migration would be:

```sql
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inventory' AND [Key] = 'enoughStockForPacking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inventory', N'enoughStockForPacking', N'Enough stock for packing', N'Nok beholdning for plukk', N'Enough stock for packing', N'Enough stock for packing')
END;
```
