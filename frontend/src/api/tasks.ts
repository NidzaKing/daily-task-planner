import { toLocalDateTime } from '../utils/dates'
import { request } from './client'
import type { SharedTask, ShareTasksRequest, Task, TaskInput } from './types'

export const getAllTasks = (): Promise<Task[]> => request('/DailyTask/get-all')

export const getTasksInRange = (start: Date, end: Date): Promise<Task[]> =>
  request('/DailyTask/get-all-date-range', {
    query: { startDate: toLocalDateTime(start), endDate: toLocalDateTime(end) },
  })

export const searchTasks = (params: {
  text?: string
  startDate?: Date
  endDate?: Date
}): Promise<Task[]> =>
  request('/DailyTask/search', {
    query: {
      inputQuery: params.text,
      startDate: params.startDate && toLocalDateTime(params.startDate),
      endDate: params.endDate && toLocalDateTime(params.endDate),
    },
  })

export const createTask = (task: TaskInput): Promise<Task> =>
  request('/DailyTask/create', { method: 'POST', body: task })

export const updateTask = (id: number, task: TaskInput): Promise<void> =>
  request(`/DailyTask/${id}`, { method: 'PUT', body: task })

export const deleteTask = (id: number): Promise<void> =>
  request(`/DailyTask/${id}`, { method: 'DELETE' })

export const deactivateTask = (id: number): Promise<void> =>
  request(`/DailyTask/deactivate/${id}`, { method: 'PUT' })

export const shareTasks = (data: ShareTasksRequest): Promise<{ message: string }> =>
  request('/DailyTask/share', { method: 'POST', body: data })

export const getSharedTasks = (): Promise<SharedTask[]> => request('/DailyTask/get-all-shared')