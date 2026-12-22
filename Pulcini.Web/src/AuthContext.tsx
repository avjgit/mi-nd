import { useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { AuthContext, type AuthContextValue } from './auth-context'
import { clearAdminSession, setAdminSession } from './auth'
import { loginAdmin } from './api'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [username, setUsername] = useState<string | null>(null)
  const [expiresAt, setExpiresAt] = useState<number | null>(null)
  const [error, setError] = useState('')
  const isAdmin = Boolean(username && expiresAt)

  useEffect(() => {
    if (!expiresAt) return
    const timeout = window.setTimeout(() => {
      clearAdminSession()
      setUsername(null)
      setExpiresAt(null)
    }, Math.max(expiresAt - Date.now(), 0))
    return () => window.clearTimeout(timeout)
  }, [expiresAt])

  const value = useMemo<AuthContextValue>(() => ({
    username,
    isAdmin,
    error,
    async signIn(enteredUsername, password) {
      setError('')
      try {
        const session = await loginAdmin(enteredUsername, password)
        const expiry = Date.parse(session.expiresAt)
        if (!Number.isFinite(expiry) || expiry <= Date.now()) {
          throw new Error('API atgrieza nederīgu administratora sesiju.')
        }
        setAdminSession(session.accessToken, expiry)
        setUsername(session.username)
        setExpiresAt(expiry)
        return true
      } catch (cause) {
        setError(cause instanceof Error ? cause.message : 'Pieteikšanās neizdevās.')
        return false
      }
    },
    signOut() {
      clearAdminSession()
      setUsername(null)
      setExpiresAt(null)
      setError('')
    },
  }), [username, isAdmin, error])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
