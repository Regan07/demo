-- Migration: Add CRM Customer Tab Field Customizations
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('customer', 'tab_tickets', 'message.ticket.tickets', 19, 1, 1, 0, 'tab');
GO