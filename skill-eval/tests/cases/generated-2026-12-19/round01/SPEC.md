# Checkout totals specification

- Tier rates are fractions of the subtotal (for example, 0.10 means 10%).
- The discount is applied to the subtotal before tax is calculated.
- Discounted totals are rounded half-up (away from zero) to the nearest cent.
- Amounts on the wire are integer cents with camelCase JSON field names
  derived from the C# DTO property names.
- A zero subtotal or zero rate leaves the amount unchanged.
