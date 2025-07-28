Delete from FieldCustomization Where Module = 'inspection' and FieldName = 'ishidden';

Delete from FieldCustomization Where Module = 'inspection' and FieldName = 'sourceforchange';



Delete from FieldCustomization Where Module = 'inspection' and FieldName = 'reasonforchange';


Update FieldCustomization Set 
IsVisible = IIF((Select top 1 Hide_Resposible_Sign_From_Inspection from CommonSetting) is null 
				OR (Select top 1 Hide_Resposible_Sign_From_Inspection from CommonSetting) = 0, 1, 0) Where Module = 'inspection' and FieldName = 'responsiblesignature';



Update FieldCustomization Set 
IsVisibleInPwa = IIF((Select top 1 Hide_Resposible_Sign_From_Inspection from CommonSetting) is null 
				OR (Select top 1 Hide_Resposible_Sign_From_Inspection from CommonSetting) = 0, 1, 0) Where Module = 'inspection' and FieldName = 'responsiblesignature';