import { AppointmentDto, isUpcoming, localLabel, sortByStart } from "./schedule";

export function renderAppointments(items: AppointmentDto[], now: Date): string {
  const upcoming = sortByStart(items).filter((item) => isUpcoming(item, now));
  if (upcoming.length === 0) {
    return `<section class="appointments"><p>No upcoming appointments.</p></section>`;
  }
  const rows = upcoming
    .map((item) => `<li><span>${localLabel(item)}</span><span>${item.patientId}</span></li>`)
    .join("");
  return `<section class="appointments"><h2>Appointments</h2><ul>${rows}</ul></section>`;
}

export function renderCount(items: AppointmentDto[], now: Date): string {
  const count = items.filter((item) => isUpcoming(item, now)).length;
  return `<p class="count">${count} upcoming</p>`;
}
