import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import * as authApi from '../api/auth'
import { onSessionExpired } from '../api/client'
import { getSession } from '../api/session'
import type { Session } from '../api/session'
import type { LoginRequest } from '../api/types'
import { AuthContext } from './authContext'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(() => getSession())

  // Refresh token je istekao ili nevažeći: API sloj nas obaveštava.
  useEffect(() => onSessionExpired(() => setSession(null)), [])

  // Prijava ili odjava u drugom tabu važi i ovde.
  useEffect(() => {
    const handleStorage = (event: StorageEvent) => {
      if (event.key === 'auth' || event.key === null) {
        setSession(getSession())
      }
    }
    window.addEventListener('storage', handleStorage)
    return () => window.removeEventListener('storage', handleStorage)
  }, [])

  const signIn = useCallback(async (credentials: LoginRequest) => {
    await authApi.login(credentials)
    setSession(getSession())
  }, [])

  const signOut = useCallback(async () => {
    await authApi.logout()
    setSession(null)
  }, [])

  const value = useMemo(
    () => ({ session, isAuthenticated: session !== null, signIn, signOut }),
    [session, signIn, signOut],
  )

  return <AuthContext value={value}>{children}</AuthContext>
}