import { CheckoutTotals, formatCents, summaryRows, tierMessage } from "./checkout";

export function renderSummary(totals: CheckoutTotals, tier?: string): string {
  const rows = summaryRows(totals)
    .map(([label, value]) => `<div class="row"><span>${label}</span><strong>${value}</strong></div>`)
    .join("");
  return `<section class="checkout-summary">
    <h2>Order summary</h2>
    <p class="tier">${tierMessage(tier)}</p>
    ${rows}
    <p class="total">Due today: ${formatCents(totals.totalCents, totals.currency)}</p>
  </section>`;
}

export function renderEmptyCart(): string {
  return `<section class="checkout-summary"><p>Your cart is empty.</p></section>`;
}

export function renderError(message: string): string {
  const safe = message.replace(/</g, "&lt;");
  return `<section class="checkout-summary error"><p>${safe}</p></section>`;
}

export function savingsBanner(totals: CheckoutTotals): string {
  const saved = totals.subtotalCents - totals.totalCents + totals.taxCents;
  if (saved <= 0) return "";
  return `<p class="savings">You saved ${formatCents(saved, totals.currency)}.</p>`;
}
