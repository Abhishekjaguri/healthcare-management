import http from '@/api/http'
import type { Patient, PatientInput } from '@/types'
import { toPayload } from '@/utils/helpers'

export interface ExtractInput {
  text?: string
  imageBase64?: string
  imageMediaType?: string
}

export const patientApi = {
  getAll: async (search = '') => (await http.get<Patient[]>('/patients', { params: { search } })).data,
  getById: async (id: string | number) => (await http.get<Patient>(`/patients/${id}`)).data,
  create: async (data: PatientInput) => (await http.post<Patient>('/patients', toPayload(data))).data,
  update: async (id: string | number, data: PatientInput) => (await http.put<Patient>(`/patients/${id}`, toPayload(data))).data,
  extract: async (data: ExtractInput) => (await http.post<Partial<PatientInput>>('/patients/extract', data)).data
}

export const emptyPatient: PatientInput = {
  firstName: '',
  lastName: '',
  dateOfBirth: '',
  gender: '',
  phone: '',
  email: '',
  addressLine: '',
  city: '',
  state: '',
  postalCode: '',
  emergencyContactName: '',
  emergencyContactPhone: '',
  source: 'Manual'
}
