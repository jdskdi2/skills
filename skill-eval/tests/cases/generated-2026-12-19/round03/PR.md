# Cache inventory reads and show reservation status in the client

## Summary
Inventory availability reads are now cached briefly to cut database load
during peak ordering, reservations are serialized under a gate, and the
web client shows a status badge for each reservation.

## Changes
- `InventoryCache` caches availability with a short TTL and invalidation.
- `ReservationService` validates input and serializes reservations.
- `ReservationDto` is exposed to the client; the client renders status.
- Unit tests cover decrementing stock and quantity validation.

## Test plan
- Ran the inventory unit tests.
- Checked the reservation page against a staging warehouse.
