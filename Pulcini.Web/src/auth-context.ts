import { createContext } from 'react'

export type AuthContextValue = {
  username: string | null
  isAdmin: boolean
  error: string
  signIn: (username: string, password: string) => Promise<boolean>
  signOut: () => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)
