-- Add vatchoice field for order module
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
    ('order', 'vatchoice', 'message.order.vatCode', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'fieldofexpertiseid' And [Module] = 'order') + 1, 0, 0, 'field');

-- Add vatchoice field for offer module
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
    ('offer', 'vatchoice', 'message.order.vatCode', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'fieldofexpertiseid' And [Module] = 'offer') + 1, 0, 0, 'field');
