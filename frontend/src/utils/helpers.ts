export const toPayload = <T extends object>(data: T) =>
  Object.fromEntries(Object.entries(data).map(([key, value]) => [key, value === '' ? null : value]))

export const toForm = <T extends object>(empty: T, data: Partial<Record<keyof T, unknown>>): T =>
  Object.fromEntries(Object.keys(empty).map((key) => [key, data[key as keyof T] ?? empty[key as keyof T]])) as T

export const formatDate = (value?: string | null) =>
  value ? new Date(value).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' }) : '-'

export const formatCurrency = (value: number) =>
  value.toLocaleString('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 })

export const today = () => new Date().toISOString().slice(0, 10)

export function getErrorMessage(error: unknown) {
  const data = (error as { response?: { data?: { message?: string; errors?: Record<string, string[]> } } }).response?.data
  if (data?.errors) return Object.values(data.errors).flat().join(' ')
  return data?.message ?? 'Could not reach the server. Check that the API is running.'
}
