import type { Task } from '../api/types'
import { endOfDay, startOfDay } from './dates'

/** A task belongs to every day its [start, end] interval overlaps. */
export const overlapsDay = (task: Task, day: Date): boolean =>
  new Date(task.startDate) <= endOfDay(day) && new Date(task.endDate) >= startOfDay(day)
