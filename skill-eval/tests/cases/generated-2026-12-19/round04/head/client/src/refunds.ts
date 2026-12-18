export interface RefundDto {
  id: string;
  orderId: string;
  amount: number;
  createdAtUtc: string;
}

export interface RefundRequest {
  orderId: string;
  amount: number;
  reason: string;
}

export async function requestRefund(
  req: RefundRequest,
  idempotencyKey: string,
): Promise<RefundDto> {
  const res = await fetch("/api/refunds", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      "Idempotency-Key": idempotencyKey,
    },
    body: JSON.stringify(req),
  });
  if (!res.ok) {
    throw new Error(`Refund failed: ${res.status}`);
  }
  return (await res.json()) as RefundDto;
}

export function formatAmount(amount: number): string {
  return `$${amount.toFixed(2)}`;
}

export function validateRefund(req: RefundRequest): string[] {
  const errors: string[] = [];
  if (!req.orderId.trim()) errors.push("Order is required.");
  if (!(req.amount > 0)) errors.push("Amount must be positive.");
  if (!req.reason.trim()) errors.push("Reason is required.");
  return errors;
}

export function refundLabel(dto: RefundDto): string {
  return `${formatAmount(dto.amount)} refunded for order ${dto.orderId}`;
}
