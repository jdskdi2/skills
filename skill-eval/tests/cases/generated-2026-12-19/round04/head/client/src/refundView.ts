import { RefundDto, formatAmount, refundLabel } from "./refunds";

export function renderRefund(dto: RefundDto): string {
  return `<section class="refund">
    <h2>Refund issued</h2>
    <p>${refundLabel(dto)}</p>
    <p>Amount: ${formatAmount(dto.amount)}</p>
    <p>Issued: ${new Date(dto.createdAtUtc).toLocaleString()}</p>
  </section>`;
}

export function renderRefundForm(orderId: string): string {
  return `<form class="refund-form" data-order="${orderId}">
    <label>Amount <input name="amount" type="number" step="0.01" min="0" /></label>
    <label>Reason <input name="reason" type="text" /></label>
    <button type="submit">Issue refund</button>
  </form>`;
}

export function renderRefundError(message: string): string {
  const safe = message.replace(/</g, "&lt;");
  return `<section class="refund error"><p>${safe}</p></section>`;
}
