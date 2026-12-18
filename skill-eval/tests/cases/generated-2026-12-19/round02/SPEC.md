# Scheduling specification

- Appointments are stored as UTC instants with an IANA time zone id.
- A daily follow-up keeps the same local wall-clock time in the
  appointment's time zone, including across daylight-saving transitions.
- Each appointment has at most one reminder, sent 24 hours before start.
- JSON field names are camelCase derived from the C# DTO property names.
- Appointments run 08:00-18:00 local time.
