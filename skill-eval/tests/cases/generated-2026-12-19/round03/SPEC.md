# Inventory reservation specification

- Availability is tracked per product and per warehouse.
- Cached availability may be stale for at most 30 seconds.
- Supplier manifests count cases of 12 units; stock is tracked in units.
- Reservation status is serialized as a JSON string (for example,
  "Confirmed"), not as a number.
- Reservations must never drive availability below zero.
