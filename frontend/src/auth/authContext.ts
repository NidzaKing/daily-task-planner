import { createContext } from 'react'
import type { Session } from '../api/session'
import type { LoginRequest } from '../api/types'

export interface AuthContextValue {
  session: Session | null
  isAuthenticated: boolean
  signIn: (credentials: LoginRequest) => Promise<void>
  signOut: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue | null>(null)