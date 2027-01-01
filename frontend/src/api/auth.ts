import { request } from './client'
import { clearSession, getSession, saveSession } from './session'
import type { LoginRequest, LoginResponse, RegisterRequest, User } from './types'

export async function login(credentials: LoginRequest): Promise<LoginResponse> {
  const session = await request<LoginResponse>('/Auth/login', {
    method: 'POST',
    body: credentials,
    auth: false,
  })
  saveSession(session)
  return session
}

export function register(data: RegisterRequest): Promise<{ user: User; message: string }> {
  return request('/Auth/register', { method: 'POST', body: data, auth: false })
}

export async function logout(): Promise<void> {
  const session = getSession()
  clearSession()

  if (session) {
    try {
      await request('/Auth/logout', {
        method: 'POST',
        body: { refreshToken: session.refreshToken },
        auth: false,
      })
    } catch {
      // lokalno smo već odjavljeni, greška servera ne menja ništa
    }
  }
}

export function requestPasswordReset(email: string): Promise<{ message: string }> {
  return request('/Auth/reset-password', { method: 'POST', query: { email }, auth: false })
}