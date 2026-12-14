import RoleHome from '@/components/RoleHome'
import { useAuth } from '@/context/AuthContext'
import FrontDeskDashboard from './FrontDeskDashboard'

export default function DashboardPage() {
  const { user } = useAuth()
  if (!user) return null
  return user.role === 'FrontDesk' || user.role === 'Admin' ? <FrontDeskDashboard /> : <RoleHome user={user} />
}
