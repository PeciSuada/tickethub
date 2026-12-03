/**
 * Date and time of an event between <input type="datetime-local"> and the API.
 *
 * The input works with LOCAL time as text ("2026-12-20T19:30"), the API with UTC ("2026-12-20T18:30:00.000Z").
 *   input -> API:  new Date("2026-12-20T19:30") is parsed as local time, toISOString() gives UTC.
 *   API -> input:  the UTC instant is shown in the local time of the browser.
 */

/** Server text -> Date. A text without a zone ("2026-12-20T18:30:00") is treated as UTC. */
export function parseServerUtc(iso: string | null | undefined): Date | null {
  if (!iso) {
    return null;
  }
  const hasZone = /(Z|[+-]\d{2}:?\d{2})$/i.test(iso);
  const date = new Date(hasZone ? iso : iso + 'Z');
  return Number.isNaN(date.getTime()) ? null : date;
}

/** UTC text from the API -> value for the datetime-local input (local time, "yyyy-MM-ddTHH:mm"). */
export function toLocalInputValue(iso: string | null | undefined): string {
  const date = parseServerUtc(iso);
  if (!date) {
    return '';
  }
  const pad = (n: number) => String(n).padStart(2, '0');
  return (
    `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}` +
    `T${pad(date.getHours())}:${pad(date.getMinutes())}`
  );
}

/** Value of the datetime-local input (local time) -> UTC ISO text for the API. Empty -> null. */
export function fromLocalInputValue(value: string | null | undefined): string | null {
  if (!value) {
    return null;
  }
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? null : date.toISOString();
}