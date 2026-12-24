-- Pier & Ledger warehouse schema for Harbor Desk.
-- SQL Server dialect. The running apps keep sample rows in memory.

CREATE TABLE StockItem (
    Sku            NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Name           NVARCHAR(80)  NOT NULL,
    Bin            NVARCHAR(20)  NOT NULL,
    OnHand         INT           NOT NULL,
    ReorderAt      INT           NOT NULL
);

CREATE TABLE SalesOrder (
    OrderNo        NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Customer       NVARCHAR(80)  NOT NULL,
    Sku            NVARCHAR(20)  NOT NULL,
    Quantity       INT           NOT NULL,
    Status         NVARCHAR(20)  NOT NULL,
    CreatedOn      DATETIME      NOT NULL
);

CREATE TABLE SupportTicket (
    TicketNo       NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Subject        NVARCHAR(120) NOT NULL,
    Detail         NVARCHAR(400) NOT NULL,
    Status         NVARCHAR(20)  NOT NULL,
    OpenedOn       DATETIME      NOT NULL
);

CREATE TABLE Shipment (
    ShipmentNo     NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Vessel         NVARCHAR(80)  NOT NULL,
    Berth          NVARCHAR(20)  NOT NULL,
    Cargo          NVARCHAR(80)  NOT NULL,
    Status         NVARCHAR(20)  NOT NULL,
    DepartsOn      DATETIME      NOT NULL
);

CREATE TABLE Vendor (
    Code           NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Name           NVARCHAR(80)  NOT NULL,
    Supplies       NVARCHAR(80)  NOT NULL,
    Phone          NVARCHAR(20)  NOT NULL
);

CREATE TABLE PurchaseRequest (
    RequestNo      NVARCHAR(20)  NOT NULL PRIMARY KEY,
    VendorCode     NVARCHAR(20)  NOT NULL,
    Item           NVARCHAR(80)  NOT NULL,
    Quantity       INT           NOT NULL,
    Status         NVARCHAR(20)  NOT NULL
);

CREATE TABLE CrewMember (
    Badge          NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Name           NVARCHAR(80)  NOT NULL,
    Role           NVARCHAR(40)  NOT NULL,
    Shift          NVARCHAR(20)  NOT NULL,
    Station        NVARCHAR(40)  NOT NULL
);
