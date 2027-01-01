export interface LoginRequest {
  username: string
  password: string
}

export interface LoginResponse {
  userId: number
  accessToken: string
  refreshToken: string
}

export interface TokenResponse {
  accessToken: string
  refreshToken: string
}

export interface RegisterRequest {
  name?: string
  lastName?: string
  username: string
  email: string
  password: string
}

export interface User {
  id: number
  name: string | null
  lastName: string | null
  username: string
  email: string
}

export interface UpdateUserRequest {
  name?: string | null
  lastName?: string | null
  username: string
  email: string
}

export interface Task {
  id: number
  title: string
  description: string | null
  startDate: string
  endDate: string
  isUrgent: boolean
  isActive: boolean
  userId: number
}

export interface TaskInput {
  title: string
  description?: string | null
  startDate: string
  endDate: string
  isUrgent: boolean
}

export interface SharedTask {
  id: number
  userId: number
  friendId: number
  title: string
  description: string | null
  startDate: string
  endDate: string
  isUrgent: boolean
}

export interface ShareTasksRequest {
  friendId: number
  taskIds: number[]
}

/** Oblik greške koju vraća backend (ProblemDetails / ValidationProblemDetails). */
export interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
}
export interface ChatHistoryMessage {
  role: 'user' | 'assistant'
  content: string
}