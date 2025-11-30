ALTER TABLE [Order]  
ADD DeliveryMethod NVARCHAR(50), PaymentMethod NVARCHAR(50);
ALTER TABLE OrderDetail  
ADD TotalPrice AS (Quantity * UnitPrice) PERSISTED;