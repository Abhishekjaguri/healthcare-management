export type Role = 'Admin' | 'Doctor' | 'Patient' | 'FrontDesk'
export type Gender = 'Male' | 'Female' | 'Other'
export type RegistrationSource = 'Manual' | 'Ai'
export type PreAuthStatus = 'Draft' | 'Submitted' | 'Approved' | 'Denied'

export interface AuthUser {
  token: string
  fullName: string
  email: string
  role: Role
}

export interface PatientInput {
  firstName: string
  lastName: string
  dateOfBirth: string
  gender: Gender | ''
  phone: string
  email: string
  addressLine: string
  city: string
  state: string
  postalCode: string
  emergencyContactName: string
  emergencyContactPhone: string
  source: RegistrationSource
}

export interface Patient extends Omit<PatientInput, 'gender' | 'email' | 'emergencyContactName' | 'emergencyContactPhone'> {
  id: number
  patientCode: string
  fullName: string
  age: number
  gender: Gender
  email: string | null
  emergencyContactName: string | null
  emergencyContactPhone: string | null
  createdAt: string
}

export interface PreAuthInput {
  patientId: number | ''
  insuranceProvider: string
  policyNumber: string
  diagnosisCode: string
  procedureCode: string
  procedureDescription: string
  requestingDoctor: string
  plannedDate: string
  estimatedCost: number | ''
  notes: string
}

export interface PreAuthorization extends Omit<PreAuthInput, 'patientId' | 'estimatedCost' | 'notes'> {
  id: number
  referenceNumber: string
  patientId: number
  patientName: string
  patientCode: string
  estimatedCost: number
  notes: string | null
  status: PreAuthStatus
  submittedAt: string | null
  decidedAt: string | null
  decisionRemarks: string | null
  createdAt: string
}

export interface DashboardStats {
  totalPatients: number
  registeredToday: number
  registeredThisWeek: number
  aiRegistrations: number
  preAuthorizationsByStatus: Record<PreAuthStatus, number>
  genderSplit: Record<Gender, number>
  lastSevenDays: { date: string; count: number }[]
  recentPatients: Patient[]
}
