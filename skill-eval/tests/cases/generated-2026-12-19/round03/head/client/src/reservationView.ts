import { ReservationDto, isConfirmed, quantityLabel, statusLabel } from "./reservations";

export function renderReservation(dto: ReservationDto): string {
  const badge = isConfirmed(dto) ? "badge-ok" : "badge-wait";
  return `<section class="reservation">
    <h2>${dto.productId}</h2>
    <p>${quantityLabel(dto)} at ${dto.warehouseId}</p>
    <span class="${badge}">${statusLabel(dto)}</span>
  </section>`;
}

export function renderReservationList(items: ReservationDto[]): string {
  if (items.length === 0) {
    return `<section class="reservations"><p>No reservations.</p></section>`;
  }
  return `<section class="reservations">${items.map(renderReservation).join("")}</section>`;
}
