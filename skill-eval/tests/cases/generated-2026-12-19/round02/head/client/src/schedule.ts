export interface AppointmentDto {
  id: string;
  startsAtUtc: string;
  timezoneId: string;
  patientId: string;
}

export async function fetchAppointments(patientId: string): Promise<AppointmentDto[]> {
  const res = await fetch(`/api/appointments?patientId=${encodeURIComponent(patientId)}`);
  if (!res.ok) {
    throw new Error(`Appointments failed: ${res.status}`);
  }
  return (await res.json()) as AppointmentDto[];
}

export function startInstant(dto: AppointmentDto): Date {
  return new Date(dto.startsAtUtc);
}

export function sortByStart(items: AppointmentDto[]): AppointmentDto[] {
  return [...items].sort((a, b) => startInstant(a).getTime() - startInstant(b).getTime());
}

export function localLabel(dto: AppointmentDto): string {
  return new Intl.DateTimeFormat("en-US", {
    timeZone: dto.timezoneId,
    dateStyle: "medium",
    timeStyle: "short",
  }).format(startInstant(dto));
}

export function isUpcoming(dto: AppointmentDto, now: Date): boolean {
  return startInstant(dto).getTime() >= now.getTime();
}

export function groupByDay(items: AppointmentDto[]): Map<string, AppointmentDto[]> {
  const groups = new Map<string, AppointmentDto[]>();
  for (const item of sortByStart(items)) {
    const key = item.startsAtUtc.slice(0, 10);
    const bucket = groups.get(key) ?? [];
    bucket.push(item);
    groups.set(key, bucket);
  }
  return groups;
}
