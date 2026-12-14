import { createContext, useContext, useState, type ReactNode } from 'react'
import { STORAGE_KEY } from '@/api/http'
import { login as loginRequest } from '@/features/auth/authApi'
import type { AuthUser } from '@/types'

interface AuthContextValue {
  user: AuthUser | null
  login: (email: string, password: string) => Promise<AuthUser>
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | null>(null)

const readUser = (): AuthUser | null => JSON.parse(localStorage.getItem(STORAGE_KEY) ?? 'null')

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState(readUser)

  const login = async (email: string, password: string) => {
    const result = await loginRequest(email, password)
    localStorage.setItem(STORAGE_KEY, JSON.stringify(result))
    setUser(result)
    return result
  }

  const logout = () => {
    localStorage.removeItem(STORAGE_KEY)
    setUser(null)
  }

  return <AuthContext.Provider value={{ user, login, logout }}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside AuthProvider')
  return context
}
