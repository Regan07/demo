# Order Table Knowledge Base

## Overview
The `Order` table stores information about customer orders, including their status, type, associated customer, and key dates. It is a central entity in the system, linking to customers, products, and order processing workflows.

## Main Fields
| Field Name         | Type           | Description                                 |
|--------------------|----------------|---------------------------------------------|
| OrderId            | int            | Unique identifier for the order             |
| OrderNumber        | string         | Human-readable order number                 |
| CustomerId         | int            | Reference to the customer                   |
| OrderStatusId      | int            | Status of the order                         |
| OrderTypeId        | int            | Type/category of the order                  |
| CreatedDate        | DateTime       | When the order was created                  |
| DueDate            | DateTime?      | When the order is due (nullable)            |
| TotalAmount        | decimal        | Total value of the order                    |
| Currency           | string         | Currency code (e.g., NOK, EUR)              |
| Description        | string         | Free-text description of the order          |
| IsActive           | bool           | Whether the order is active                 |

## Usage Notes
- `OrderStatusId` links to the order status reference table.
- `OrderTypeId` defines the business process or product type.
- `CustomerId` is a foreign key to the customer table.
- `DueDate` may be null for open-ended or ongoing orders.
- `IsActive` is used for soft deletion or archiving.

## Sample Record Values
| OrderId | OrderNumber | CustomerId | OrderStatusId | OrderTypeId | CreatedDate          | DueDate              | TotalAmount | Currency | Description                | IsActive |
|---------|-------------|------------|---------------|-------------|----------------------|----------------------|-------------|----------|----------------------------|----------|
| 1001    | ORD-2025-01 | 501        | 1             | 2           | 2025-06-01T09:30:00Z | 2025-06-15T17:00:00Z | 12500.00    | NOK      | Annual maintenance order   | true     |
| 1002    | ORD-2025-02 | 502        | 2             | 1           | 2025-06-05T14:10:00Z | 2025-06-20T12:00:00Z | 3200.50     | EUR      | Emergency repair           | true     |
| 1003    | ORD-2025-03 | 503        | 3             | 3           | 2025-06-10T08:00:00Z |                      | 0.00        | NOK      | Cancelled by customer      | false    |

- The above records illustrate typical values, including a cancelled order (inactive), an order in EUR, and a maintenance order.
- Adjust field names and types as needed to match your actual schema.
