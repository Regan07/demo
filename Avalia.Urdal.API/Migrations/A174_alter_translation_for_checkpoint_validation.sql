UPDATE [Translation] SET
En_Value = 'You can not complete the checklist because one radio button is valued 3 or 2',
No_Value = 'Du kan ikke godkjenne kontrollen fordi et valg er satt til 3 eller 2',
[Po_Value] = 'You can not complete the checklist because one radio button is valued 3 or 2',
[Sw_Value] = 'You can not complete the checklist because one radio button is valued 3 or 2'
where [SectionKey] = 'checklist' AND [Key] = 'radioStatusThreeInvalidMsg';