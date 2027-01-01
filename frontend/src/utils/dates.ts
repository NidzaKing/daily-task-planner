const pad = (value: number): string => String(value).padStart(2, '0')

/** Lokalno vreme bez oznake vremenske zone, npr. 2026-12-08T18:00:00 */
export function toLocalDateTime(date: Date): string {
  const day = `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`
  const time = `${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
  return `${day}T${time}`
}

/** Samo datum, npr. 2026-12-08 (za polja koja su DateOnly na backendu) */
export function toDateOnly(date: Date): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`
}

export function startOfDay(date: Date): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate(), 0, 0, 0)
}

export function endOfDay(date: Date): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate(), 23, 59, 59)
}

export function addDays(date: Date, days: number): Date {
  const result = new Date(date)
  result.setDate(result.getDate() + days)
  return result
}

/** Monday 00:00 of the week the date belongs to. */
export function startOfWeek(date: Date): Date {
  // getDay(): Sunday = 0 ... Saturday = 6, so shift it to Monday = 0 ... Sunday = 6
  const daysSinceMonday = (date.getDay() + 6) % 7
  return addDays(startOfDay(date), -daysSinceMonday)
}
