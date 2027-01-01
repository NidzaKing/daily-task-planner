import { request } from './client'
import type { UpdateUserRequest, User } from './types'

export const getAllUsers = (): Promise<User[]> => request('/Users/get-all')

export const getCurrentUser = (): Promise<User> => request('/Users/me')

export const updateUser = (id: number, data: UpdateUserRequest): Promise<void> =>
  request(`/Users/${id}`, { method: 'PUT', body: data })