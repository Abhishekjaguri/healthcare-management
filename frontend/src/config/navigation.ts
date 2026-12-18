import { Building2, ClipboardCheck, LayoutDashboard, UserPlus, Users, type LucideIcon } from 'lucide-react'
import type { Role } from '@/types'

export interface NavItem {
  label: string
  path: string
  icon: LucideIcon
  roles: Role[]
}

const frontDesk: Role[] = ['FrontDesk', 'Admin']

export const navigation: NavItem[] = [
  { label: 'Dashboard', path: '/', icon: LayoutDashboard, roles: ['FrontDesk', 'Admin', 'Doctor', 'Patient'] },
  { label: 'Register patient', path: '/patients/new', icon: UserPlus, roles: frontDesk },
  { label: 'Patients', path: '/patients', icon: Users, roles: frontDesk },
  { label: 'Pre-authorizations', path: '/pre-authorizations', icon: ClipboardCheck, roles: frontDesk },
  { label: 'HRMS', path: '/hrms', icon: Building2, roles: ['Admin'] }
]

export const roleLabels: Record<Role, string> = {
  Admin: 'Administrator',
  Doctor: 'Doctor',
  Patient: 'Patient',
  FrontDesk: 'Front desk'
}
