# Support partial refunds and extend the refund window to 90 days

## Summary
Support can now issue partial refunds (for example, refunding one item
from a multi-item order) instead of only full-order refunds, and the
refund window is extended from 30 days to 90 days after the order date.

## Changes
- `RefundService` accepts partial amounts, tracks the refunded total per
  order, and honours idempotency keys on retries.
- `RefundDto`/`RefundRequest` are exposed to the client.
- The client gains a refund form and result view.
- Unit tests cover partial refunds and amount validation.

## Test plan
- Ran the payments unit tests.
- Issued a partial refund against a staging order.
