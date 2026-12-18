export interface CheckoutTotals {
  subtotalCents: number;
  discountTotalCents: number;
  taxCents: number;
  totalCents: number;
  currency: string;
}

export interface CheckoutRequest {
  cartId: string;
  region: string;
  tier?: string;
}

export async function fetchTotals(req: CheckoutRequest): Promise<CheckoutTotals> {
  const res = await fetch("/api/checkout/totals", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(req),
  });
  if (!res.ok) {
    throw new Error(`Checkout totals failed: ${res.status}`);
  }
  return (await res.json()) as CheckoutTotals;
}

export function formatCents(cents: number, currency: string): string {
  const amount = (cents / 100).toFixed(2);
  return currency === "USD" ? `$${amount}` : `${amount} ${currency}`;
}

export function savingsCents(totals: CheckoutTotals): number {
  return totals.subtotalCents - totals.discountTotalCents;
}

export function summaryRows(totals: CheckoutTotals): Array<[string, string]> {
  return [
    ["Subtotal", formatCents(totals.subtotalCents, totals.currency)],
    ["After discount", formatCents(totals.discountTotalCents, totals.currency)],
    ["Tax", formatCents(totals.taxCents, totals.currency)],
    ["Total", formatCents(totals.totalCents, totals.currency)],
  ];
}

export function tierMessage(tier: string | undefined): string {
  switch ((tier ?? "").toLowerCase()) {
    case "gold":
      return "Gold loyalty pricing applied.";
    case "silver":
      return "Silver loyalty pricing applied.";
    case "bronze":
      return "Bronze loyalty pricing applied.";
    default:
      return "Standard pricing applied.";
  }
}

export function validateRequest(req: CheckoutRequest): string[] {
  const errors: string[] = [];
  if (!req.cartId.trim()) errors.push("Cart is required.");
  if (!req.region.trim()) errors.push("Region is required.");
  if (req.tier && !["gold", "silver", "bronze"].includes(req.tier.toLowerCase())) {
    errors.push("Unknown tier.");
  }
  return errors;
}
