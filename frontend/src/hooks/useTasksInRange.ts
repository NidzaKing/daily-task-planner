import { useEffect, useState } from 'react'
import { getTasksInRange } from '../api/tasks'
import type { Task } from '../api/types'

interface RangeResult {
  startTime: number
  endTime: number
  tasks: Task[]
  hasError: boolean
}

const NO_TASKS: Task[] = []

/** Loads the active tasks that overlap the given range, and reloads them when the range changes. */
export function useTasksInRange(start: Date, end: Date) {
  // Date objects are compared by reference, so the effect depends on their numeric values.
  const startTime = start.getTime()
  const endTime = end.getTime()
  const [result, setResult] = useState<RangeResult | null>(null)

  useEffect(() => {
    // Ignore a slow response if the user has already moved to another range.
    let cancelled = false

    getTasksInRange(new Date(startTime), new Date(endTime))
      .then((data) => {
        if (!cancelled) {
          setResult({ startTime, endTime, tasks: data.filter((task) => task.isActive), hasError: false })
        }
      })
      .catch(() => {
        if (!cancelled) {
          setResult({ startTime, endTime, tasks: NO_TASKS, hasError: true })
        }
      })

    return () => {
      cancelled = true
    }
  }, [startTime, endTime])

  // Derived, not stored: we are loading while the last result is for a different range.
  if (result?.startTime !== startTime || result.endTime !== endTime) {
    return { tasks: NO_TASKS, isLoading: true, hasError: false }
  }
  return { tasks: result.tasks, isLoading: false, hasError: result.hasError }
}
