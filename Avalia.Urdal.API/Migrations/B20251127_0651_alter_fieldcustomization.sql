Update FieldCustomization Set FieldType = 'date' Where Module = 'offer' and Type = 'field' and FieldName = 'startdate';

Update FieldCustomization Set FieldType = 'date' Where Module = 'offer' and Type = 'field' and FieldName = 'enddate';

Update FieldCustomization Set FieldType = 'date' Where Module = 'order' and Type = 'field' and FieldName = 'startdate';

Update FieldCustomization SET DefaultValue = 'today'  Where Module = 'order' And FieldName = 'startdate';

Update FieldCustomization Set FieldType = 'date' Where Module = 'order' and Type = 'field' and FieldName = 'enddate';
