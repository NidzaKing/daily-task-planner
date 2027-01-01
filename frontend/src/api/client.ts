import { API_URL } from './config'
import { clearSession, getSession, saveSession } from './session'
import type { ProblemDetails, TokenResponse } from './types'

export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

type QueryValue = string | number | boolean | null | undefined

interface RequestOptions {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  body?: unknown
  query?: Record<string, QueryValue>
  /** Šalje token i pokušava osvežavanje na 401. Podrazumevano true. */
  auth?: boolean
  /** Kako se čita odgovor. Podrazumevano 'json'. */
  parseAs?: 'json' | 'text'
}

// ---------- Obaveštenje kad prijava definitivno istekne ----------
const expiredListeners = new Set<() => void>()

export function onSessionExpired(listener: () => void): () => void {
  expiredListeners.add(listener)
  return () => {
    expiredListeners.delete(listener)
  }
}

function notifySessionExpired(): void {
  clearSession()
  expiredListeners.forEach((listener) => listener())
}

// ---------- Slanje zahteva ----------
function buildUrl(path: string, query?: Record<string, QueryValue>): string {
  const params = new URLSearchParams()
  for (const [key, value] of Object.entries(query ?? {})) {
    if (value !== undefined && value !== null && value !== '') {
      params.set(key, String(value))
    }
  }
  const queryString = params.toString()
  return `${API_URL}${path}${queryString ? `?${queryString}` : ''}`
}

async function send(
  path: string,
  options: RequestOptions,
  token: string | undefined,
): Promise<Response> {
  const headers: Record<string, string> = {}
  if (options.body !== undefined) {
    headers['Content-Type'] = 'application/json'
  }
  if (token) {
    headers.Authorization = `Bearer ${token}`
  }

  try {
    return await fetch(buildUrl(path, options.query), {
      method: options.method ?? 'GET',
      headers,
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
    })
  } catch {
    throw new ApiError(0, 'Cannot reach the server. Please try again later.')
  }
}

// ---------- Osvežavanje tokena ----------
let refreshPromise: Promise<string | null> | null = null

async function doRefresh(): Promise<string | null> {
  const session = getSession()
  if (!session) {
    return null
  }

  const response = await send(
    '/Auth/refresh-token',
    {
      method: 'POST',
      body: { userId: session.userId, refreshToken: session.refreshToken },
    },
    undefined,
  )

  if (!response.ok) {
    if (response.status >= 400 && response.status < 500) {
      notifySessionExpired()
    }
    return null
  }

  const tokens = (await response.json()) as TokenResponse
  saveSession({ ...session, ...tokens })
  return tokens.accessToken
}

/** Više istovremenih zahteva deli JEDNO osvežavanje (refresh token se troši pri upotrebi). */
function refreshAccessToken(): Promise<string | null> {
  refreshPromise ??= doRefresh().finally(() => {
    refreshPromise = null
  })
  return refreshPromise
}

// ---------- Greške ----------
async function toApiError(response: Response): Promise<ApiError> {
  let message = response.statusText || 'Request failed'

  try {
    const problem = (await response.json()) as ProblemDetails
    const firstValidationError = problem.errors ? Object.values(problem.errors).flat()[0] : undefined
    message = firstValidationError ?? problem.detail ?? problem.title ?? message
  } catch {
    // telo odgovora nije JSON, ostaje podrazumevana poruka
  }

  return new ApiError(response.status, message)
}

// ---------- Glavna funkcija ----------
export async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const useAuth = options.auth ?? true

  let response = await send(path, options, useAuth ? getSession()?.accessToken : undefined)

  if (response.status === 401 && useAuth && getSession()) {
    const newToken = await refreshAccessToken()
    if (newToken) {
      response = await send(path, options, newToken)
    }
  }

  if (!response.ok) {
    throw await toApiError(response)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (options.parseAs === 'text' ? await response.text() : await response.json()) as T
}