interface DateFormatterProps {
  value: string | Date
  showTime?: boolean
}

const pad = (value: number): string => String(value).padStart(2, '0')

const DateFormatter = ({ value, showTime = true }: DateFormatterProps) => {
  const date = new Date(value)

  if (Number.isNaN(date.getTime())) {
    return <span className="date-error">—</span>
  }

  const day = `${pad(date.getDate())}/${pad(date.getMonth() + 1)}/${date.getFullYear()}`
  const text = showTime ? `${day} ${pad(date.getHours())}:${pad(date.getMinutes())}` : day

  return <span className="formatted-date">{text}</span>
}

export default DateFormatter