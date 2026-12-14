import http from '@/api/http'
import type { DashboardStats } from '@/types'

export const getFrontDeskStats = async () => (await http.get<DashboardStats>('/dashboard/front-desk')).data
