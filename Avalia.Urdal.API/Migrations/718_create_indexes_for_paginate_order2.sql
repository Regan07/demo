CREATE INDEX idx_order_number ON [Order] (Number);

CREATE INDEX idx_order_name ON [Order] ([Name]);

CREATE INDEX idx_order_customerid ON [Order] (CustomerId);

CREATE INDEX idx_order_status ON [Order] ([Status]);

CREATE INDEX idx_customer_name ON [Customer] ([Name]);

CREATE INDEX idx_orderbuilding_order_id ON [OrderBuilding] (Order_Id);

CREATE INDEX idx_orderbuilding_building_id ON [OrderBuilding] (Building_Id);

CREATE INDEX idx_orderequipment_equipment_id ON OrderEquipment (Equipment_Id);

CREATE INDEX idx_product_number ON Product (Number);

CREATE INDEX idx_product_name ON Product ([Name]);

CREATE INDEX idx_product_isactive ON Product (IsActive);

CREATE INDEX idx_productsupplier_productid ON ProductSupplier (ProductId);

CREATE INDEX idx_productsupplier_supplierid ON ProductSupplier (SupplierId);

CREATE INDEX idx_productsupplier_ismain ON ProductSupplier (IsMain);

CREATE INDEX idx_offerbuilding_building_id ON OfferBuilding (Building_Id);

CREATE INDEX idx_offerbuilding_offer_id ON OfferBuilding (Offer_Id);

CREATE INDEX idx_offer_offer_number ON Offer (Number);