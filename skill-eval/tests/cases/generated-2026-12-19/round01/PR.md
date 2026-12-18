# Add loyalty tier discount to checkout totals

## Summary
Checkout totals now apply the customer's loyalty tier discount before tax
and expose the discounted subtotal to the web client so the order summary
can show subtotal, discounted amount, tax, and total.

## Changes
- `DiscountService` calculates discounted totals and tier labels.
- `CheckoutTotals` gains a discounted-total field (integer cents).
- The client summary renders the new breakdown rows and a savings banner.
- Unit tests cover zero-discount, tax, tier labels, and gift-card carts.

## Test plan
- Ran the checkout unit tests.
- Manually checked the summary page for gold, silver, and standard carts.
