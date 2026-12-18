export interface ReservationDto {
  id: string;
  productId: string;
  warehouseId: string;
  quantityUnits: number;
  status: number;
}

export async function fetchReservation(id: string): Promise<ReservationDto> {
  const res = await fetch(`/api/reservations/${encodeURIComponent(id)}`);
  if (!res.ok) {
    throw new Error(`Reservation failed: ${res.status}`);
  }
  return (await res.json()) as ReservationDto;
}

export function isConfirmed(dto: ReservationDto): boolean {
  return dto.status === 1;
}

export function statusLabel(dto: ReservationDto): string {
  if (isConfirmed(dto)) return "Confirmed";
  if (dto.status === 2) return "Cancelled";
  return "Pending";
}

export function quantityLabel(dto: ReservationDto): string {
  return `${dto.quantityUnits} units`;
}

export function sortByWarehouse(items: ReservationDto[]): ReservationDto[] {
  return [...items].sort((a, b) => a.warehouseId.localeCompare(b.warehouseId));
}

export function totalUnits(items: ReservationDto[]): number {
  return items.reduce((sum, item) => sum + item.quantityUnits, 0);
}
