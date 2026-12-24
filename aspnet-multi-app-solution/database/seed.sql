-- Sample rows that match the in-memory Harbor Desk stores.

INSERT INTO StockItem (Sku, Name, Bin, OnHand, ReorderAt) VALUES
    (N'ROPE-12', N'12 mm dock line', N'A-04', 46, 20),
    (N'LAMP-08', N'Pier lamp oil, 8 L', N'B-11', 9, 12),
    (N'CRATE-S', N'Small oak crate', N'C-02', 120, 40),
    (N'GLOVE-L', N'Deck gloves, large', N'A-19', 18, 15);

INSERT INTO SalesOrder (OrderNo, Customer, Sku, Quantity, Status, CreatedOn) VALUES
    (N'PO-1041', N'North Quay Chandlery', N'ROPE-12', 8, N'Packed', '2026-12-21T09:10:00'),
    (N'PO-1042', N'Lantern House', N'LAMP-08', 4, N'Picking', '2026-12-22T14:40:00'),
    (N'PO-1043', N'East Slip Co-op', N'CRATE-S', 20, N'Open', '2026-12-23T08:05:00');

INSERT INTO SupportTicket (TicketNo, Subject, Detail, Status, OpenedOn) VALUES
    (N'T-220', N'Lamp oil drum seepage', N'Drum on pallet B-11 left a ring on the floor.', N'Open', '2026-12-22T16:12:00'),
    (N'T-221', N'Crane window stuck', N'Cab window on crane 2 will not latch.', N'Waiting', '2026-12-23T07:48:00');

INSERT INTO Shipment (ShipmentNo, Vessel, Berth, Cargo, Status, DepartsOn) VALUES
    (N'SH-310', N'Mara Tide', N'North 2', N'Dock line and crates', N'Loading', '2026-12-24T16:00:00'),
    (N'SH-311', N'East Slip', N'South 1', N'Lamp oil drums', N'Waiting', '2026-12-24T18:30:00'),
    (N'SH-312', N'Quay Runner', N'North 4', N'Deck gloves', N'Sailed', '2026-12-23T21:10:00');

INSERT INTO Vendor (Code, Name, Supplies, Phone) VALUES
    (N'ROPECO', N'North Quay Rope Co.', N'Dock line and fenders', N'555-0142'),
    (N'LAMP', N'Lantern House Supply', N'Lamp oil and wicks', N'555-0190'),
    (N'OAK', N'East Slip Mill', N'Crates and dunnage', N'555-0118');

INSERT INTO PurchaseRequest (RequestNo, VendorCode, Item, Quantity, Status) VALUES
    (N'PR-87', N'LAMP', N'Pier lamp oil, 8 L', 12, N'Open');

INSERT INTO CrewMember (Badge, Name, Role, Shift, Station) VALUES
    (N'C-114', N'Rhea Calder', N'Warehouse lead', N'Day', N'Stock card'),
    (N'C-115', N'Owen Pike', N'Crane operator', N'Day', N'North 2'),
    (N'C-116', N'Mina Shore', N'Picker', N'Day', N'Aisle C'),
    (N'C-117', N'Jules Hart', N'Night watch', N'Night', N'Gate');
