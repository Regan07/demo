-- Migration: Ensure state 2 is included in PWA 'My order' behavior
-- Sets the ShowInPWAMyOrderPage bit for OrderStatusList items that have Status = 2
-- This keeps behavior consistent with the previous hard-coded userstate = 2 checks

UPDATE OrderStatusList
SET ShowInPWAMyOrderPage = 1
WHERE Status = 2;
