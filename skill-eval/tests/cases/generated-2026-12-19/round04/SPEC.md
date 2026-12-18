# Refund specification

- Partial refunds are allowed; each request amount is the amount of that
  refund alone, not a cumulative total.
- The sum of all refunds for an order must never exceed the order total,
  including under concurrent requests.
- Refunds are allowed up to 90 days after the order was placed.
- Retrying with the same idempotency key returns the original refund.
- Amounts are rounded half-up (away from zero) to the nearest cent.
