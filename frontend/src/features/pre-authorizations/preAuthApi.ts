import http from '@/api/http'
import type { PreAuthInput, PreAuthorization, PreAuthStatus } from '@/types'
import { toPayload } from '@/utils/helpers'

export const preAuthApi = {
  getAll: async (status?: PreAuthStatus) => (await http.get<PreAuthorization[]>('/pre-authorizations', { params: { status } })).data,
  getById: async (id: string | number) => (await http.get<PreAuthorization>(`/pre-authorizations/${id}`)).data,
  create: async (data: PreAuthInput, submit: boolean) =>
    (await http.post<PreAuthorization>('/pre-authorizations', { ...toPayload(data), submit })).data,
  update: async (id: string | number, data: PreAuthInput, submit: boolean) =>
    (await http.put<PreAuthorization>(`/pre-authorizations/${id}`, { ...toPayload(data), submit })).data,
  decide: async (id: string | number, approved: boolean, remarks: string) =>
    (await http.post<PreAuthorization>(`/pre-authorizations/${id}/decision`, { approved, remarks })).data
}

export const emptyPreAuth: PreAuthInput = {
  patientId: '',
  insuranceProvider: '',
  policyNumber: '',
  diagnosisCode: '',
  procedureCode: '',
  procedureDescription: '',
  requestingDoctor: '',
  plannedDate: '',
  estimatedCost: '',
  notes: ''
}
