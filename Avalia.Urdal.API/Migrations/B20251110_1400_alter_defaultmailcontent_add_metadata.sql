-- Migration: Improve existing DefaultMailContent table with metadata columns
-- Date: 2025-11-10
-- Description: Add metadata columns to existing DefaultMailContent table
-- Note: Action column remains the unique identifier for each template type
-- Note: Translations handled by existing Translation table (no Language column needed)
-- Approach: Single row per action, use translation keys for multi-language support

-- ========================================
-- STEP 1: Add new columns to existing DefaultMailContent table
-- ========================================

-- Check and add ModifiedBy column
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('DefaultMailContent') AND name = 'ModifiedBy')
BEGIN
    ALTER TABLE DefaultMailContent ADD ModifiedBy INT NULL;
    PRINT 'ModifiedBy column added';
END

-- Check and add ModuleId column
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('DefaultMailContent') AND name = 'ModuleId')
BEGIN
    ALTER TABLE DefaultMailContent ADD ModuleId INT NULL;
    PRINT 'ModuleId column added';
END

-- Check and add Title column
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('DefaultMailContent') AND name = 'Title')
BEGIN
    ALTER TABLE DefaultMailContent ADD Title NVARCHAR(255) NULL;
    PRINT 'Title column added';
END

-- Check and add AllowSubjectToEdit column
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('DefaultMailContent') AND name = 'AllowSubjectToEdit')
BEGIN
    ALTER TABLE DefaultMailContent ADD AllowSubjectToEdit BIT NULL;
    PRINT 'AllowSubjectToEdit column added';
END

GO

-- ========================================
-- STEP 3: Populate ModuleId and Title for existing templates
-- ========================================

-- Orders (Module 1)
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.order.orderConfirmation', AllowSubjectToEdit = 1 WHERE action = 'order_order_confirmation';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.order.serviceReport', AllowSubjectToEdit = 1 WHERE action = 'order_service_report';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.order.serviceReportWithChecklist', AllowSubjectToEdit = 1 WHERE action = 'order_service_report_with_checklists';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.order.proformaInvoice', AllowSubjectToEdit = 1 WHERE action = 'order_proforma_invoice';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'order_checklists_email';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.order.orderNotification', AllowSubjectToEdit = 1 WHERE action = 'order_order_notification';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.offer.offerPdf', AllowSubjectToEdit = 1 WHERE action = 'order_offer_pdf';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.offer.asOfferCreationNotification', AllowSubjectToEdit = 1 WHERE action = 'order_as_offer_creation_notification';
UPDATE DefaultMailContent SET ModuleId = 1, Title = 'message.offer.asOfferCustomerStatusChangeNotification', AllowSubjectToEdit = 1 WHERE action = 'order_as_offer_customer_status_change_notification';

-- Customers (Module 2)
UPDATE DefaultMailContent SET ModuleId = 2, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'customer_checklists_email';

-- Equipment (Module 3)
UPDATE DefaultMailContent SET ModuleId = 3, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'equipment_checklists_email';

-- Offers (Module 4)
UPDATE DefaultMailContent SET ModuleId = 4, Title = 'message.reports.sendOffer', AllowSubjectToEdit = 1 WHERE action = 'offer_send_offer';
UPDATE DefaultMailContent SET ModuleId = 4, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'offer_checklists_email';
UPDATE DefaultMailContent SET ModuleId = 4, Title = 'message.offer.offerNotification', AllowSubjectToEdit = 1 WHERE action = 'offer_offer_notification';

-- Tasks (Module 12)
UPDATE DefaultMailContent SET ModuleId = 12, Title = 'message.task.newTask', AllowSubjectToEdit = 1 WHERE action = 'task_created_new';
UPDATE DefaultMailContent SET ModuleId = 12, Title = 'message.task.closed', AllowSubjectToEdit = 1 WHERE action = 'task_status_closed';

-- Invoices (Module 16)
UPDATE DefaultMailContent SET ModuleId = 16, Title = 'message.invoice.sendInvoice', AllowSubjectToEdit = 1 WHERE action = 'invoice_send_invoice';
UPDATE DefaultMailContent SET ModuleId = 16, Title = 'message.invoice.sendCreditNote', AllowSubjectToEdit = 1 WHERE action = 'invoice_send_credit_note';
UPDATE DefaultMailContent SET ModuleId = 16, Title = 'message.invoice.sendInvoiceReminder', AllowSubjectToEdit = 1 WHERE action = 'invoice_send_invoice_reminder';

-- Warehouse (Module 17)
UPDATE DefaultMailContent SET ModuleId = 17, Title = 'message.whOrder.supplierOrder', AllowSubjectToEdit = 1 WHERE action = 'warehouse_supplier_order';
UPDATE DefaultMailContent SET ModuleId = 17, Title = 'message.whOrder.adjustmentOrder', AllowSubjectToEdit = 1 WHERE action = 'warehouse_adjustment_order';
UPDATE DefaultMailContent SET ModuleId = 17, Title = 'message.whOrder.returnOrder', AllowSubjectToEdit = 1 WHERE action = 'warehouse_return_order';
UPDATE DefaultMailContent SET ModuleId = 17, Title = 'message.whOrder.transferOrder', AllowSubjectToEdit = 1 WHERE action = 'warehouse_transfer_order';

-- Calendar (Module 19)
UPDATE DefaultMailContent SET ModuleId = 19, Title = 'message.appointment.newAppointment', AllowSubjectToEdit = 1 WHERE action = 'calendar_appointment_created';
UPDATE DefaultMailContent SET ModuleId = 19, Title = 'message.appointment.updateAppointment', AllowSubjectToEdit = 1 WHERE action = 'calendar_appointment_updated';
UPDATE DefaultMailContent SET ModuleId = 19, Title = 'message.appointment.remindAppointment', AllowSubjectToEdit = 1 WHERE action = 'calendar_appointment_reminder';

-- Inspections (Module 20)
UPDATE DefaultMailContent SET ModuleId = 20, Title = 'message.common.send', AllowSubjectToEdit = 1 WHERE action = 'inspection_send';
UPDATE DefaultMailContent SET ModuleId = 20, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'inspection_checklists_email';
UPDATE DefaultMailContent SET ModuleId = 20, Title = 'message.common.massInspectionSend', AllowSubjectToEdit = 1 WHERE action = 'mass_inspection_send';

-- HSE (Module 21)
UPDATE DefaultMailContent SET ModuleId = 21, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'hse_checklists_email';

-- Expenses (Module 22)
UPDATE DefaultMailContent SET ModuleId = 22, Title = 'message.common.sendNotification', AllowSubjectToEdit = 1 WHERE action = 'expense_notification';
UPDATE DefaultMailContent SET ModuleId = 22, Title = 'message.common.reportPDFTemplate', AllowSubjectToEdit = 1 WHERE action = 'expense_sendpdf_email';

-- Bookings (Module 26)
UPDATE DefaultMailContent SET ModuleId = 26, Title = 'message.booking.sendNotificationEquipment', AllowSubjectToEdit = 0 WHERE action = 'booking_send_notification';
UPDATE DefaultMailContent SET ModuleId = 26, Title = 'message.booking.sendNotificationOrder', AllowSubjectToEdit = 0 WHERE action = 'booking_send_notification_order';

-- Internal Equipment (Module 27)
UPDATE DefaultMailContent SET ModuleId = 27, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'internalequipment_checklists_email';

-- Production Order (Module 28)
UPDATE DefaultMailContent SET ModuleId = 28, Title = 'message.order.checklistsEmail', AllowSubjectToEdit = 1 WHERE action = 'productionorder_checklists_email';

-- Standard Footer (Module 999)
UPDATE DefaultMailContent SET ModuleId = 999, Title = 'message.settings.standardFooter', AllowSubjectToEdit = 0 WHERE action = 'standard_footer';

GO

-- ========================================

GO
