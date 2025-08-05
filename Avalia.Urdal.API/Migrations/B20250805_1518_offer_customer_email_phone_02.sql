ALTER TABLE [Offer]
  ADD [CustomerEmail] VARCHAR(255) NULL,
	  [CustomerPhone_Dialcode] VARCHAR(80) NULL,
	  [CustomerPhone] VARCHAR(80) NULL;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('offer', 'customeremail', 'message.customer.customerEmail', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'deliveryaddress') + 1, 1, 1, 0, 'field');

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('offer', 'customerphone', 'message.customer.phone', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'deliveryaddress') + 1, 1, 1, 0, 'field');