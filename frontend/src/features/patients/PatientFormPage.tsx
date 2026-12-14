import { useEffect, useState, type ChangeEvent, type FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Alert from '@/components/Alert'
import Field from '@/components/Field'
import PageHeader from '@/components/PageHeader'
import type { PatientInput } from '@/types'
import { getErrorMessage, toForm, today } from '@/utils/helpers'
import AiCapture from './AiCapture'
import { emptyPatient, patientApi } from './patientApi'

export default function PatientFormPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [form, setForm] = useState<PatientInput>(emptyPatient)
  const [mode, setMode] = useState<'manual' | 'ai'>('manual')
  const [notice, setNotice] = useState('')
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    if (id) patientApi.getById(id).then((p) => setForm(toForm(emptyPatient, p))).catch((e) => setError(getErrorMessage(e)))
  }, [id])

  const set = (key: keyof PatientInput) => (e: ChangeEvent<HTMLInputElement | HTMLSelectElement>) =>
    setForm({ ...form, [key]: e.target.value })

  const applyExtracted = (data: Partial<PatientInput>) => {
    const found = Object.fromEntries(Object.entries(data).filter(([key, value]) => value && key !== 'source'))
    setForm({ ...form, ...found, source: 'Ai' })
    setNotice(`Filled ${Object.keys(found).length} fields. Check each one before saving.`)
  }

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError('')
    try {
      const patient = id ? await patientApi.update(id, form) : await patientApi.create(form)
      navigate(`/patients/${patient.id}`)
    } catch (e) {
      setError(getErrorMessage(e))
      setSaving(false)
    }
  }

  return (
    <>
      <PageHeader title={id ? 'Edit patient' : 'Register patient'}
        subtitle={id ? 'Update demographic and contact details.' : 'Create a new patient record.'} />

      {!id && (
        <div className="tabs" role="tablist">
          <button type="button" role="tab" aria-selected={mode === 'manual'} onClick={() => setMode('manual')}>Enter manually</button>
          <button type="button" role="tab" aria-selected={mode === 'ai'} onClick={() => setMode('ai')}>Fill with AI</button>
        </div>
      )}
      {!id && mode === 'ai' && <AiCapture onExtracted={applyExtracted} />}

      <form className="panel form" onSubmit={submit}>
        <Alert message={notice} tone="info" />
        <Alert message={error} />

        <h2>Personal details</h2>
        <div className="form-grid">
          <Field label="First name" value={form.firstName} onChange={set('firstName')} required maxLength={50} />
          <Field label="Last name" value={form.lastName} onChange={set('lastName')} required maxLength={50} />
          <Field label="Date of birth" type="date" value={form.dateOfBirth} onChange={set('dateOfBirth')} max={today()} required />
          <Field label="Gender" required>
            <select value={form.gender} onChange={set('gender')} required>
              <option value="">Select</option>
              <option>Male</option>
              <option>Female</option>
              <option>Other</option>
            </select>
          </Field>
        </div>

        <h2>Contact</h2>
        <div className="form-grid">
          <Field label="Phone" type="tel" value={form.phone} onChange={set('phone')} required maxLength={20} />
          <Field label="Email" type="email" value={form.email} onChange={set('email')} maxLength={100} />
          <Field label="Address" value={form.addressLine} onChange={set('addressLine')} required maxLength={200} wide />
          <Field label="City" value={form.city} onChange={set('city')} required maxLength={50} />
          <Field label="State" value={form.state} onChange={set('state')} required maxLength={50} />
          <Field label="Postal code" value={form.postalCode} onChange={set('postalCode')} required maxLength={10} />
        </div>

        <h2>Emergency contact</h2>
        <div className="form-grid">
          <Field label="Name" value={form.emergencyContactName} onChange={set('emergencyContactName')} maxLength={100} />
          <Field label="Phone" type="tel" value={form.emergencyContactPhone} onChange={set('emergencyContactPhone')} maxLength={20} />
        </div>

        <div className="form-actions">
          <button type="button" className="button ghost" onClick={() => navigate(-1)}>Cancel</button>
          <button className="button primary" disabled={saving}>{saving ? 'Saving' : id ? 'Save changes' : 'Register patient'}</button>
        </div>
      </form>
    </>
  )
}
