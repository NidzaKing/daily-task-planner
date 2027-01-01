import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from './useAuth'

/** Stranice samo za prijavljene. */
export function ProtectedRoute() {
  const { isAuthenticated } = useAuth()
  return isAuthenticated ? <Outlet /> : <Navigate to="/login" replace />
}

/** Stranice samo za neprijavljene (prijava, registracija). */
export function GuestRoute() {
  const { isAuthenticated } = useAuth()
  return isAuthenticated ? <Navigate to="/tasks" replace /> : <Outlet />
}