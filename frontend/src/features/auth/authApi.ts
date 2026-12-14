import http from '@/api/http'
import type { AuthUser } from '@/types'

export const login = async (email: string, password: string) =>
  (await http.post<AuthUser>('/auth/login', { email, password })).data
