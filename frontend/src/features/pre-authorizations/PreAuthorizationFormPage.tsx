import { useEffect, useState, type ChangeEvent } from 'react'
import { useNavigate, useParams, useSearchParams } from 'react-router-dom'
import Alert from '@/components/Alert'
import Field from '@/components/Field'
import PageHeader from '@/components/PageHeader'
import StatusBadge from '@/components/StatusBadge'
import { patientApi } from '@/features/patients/patientApi'
import type { Patient, PreAuthInput, PreAuthorization } from '@/types'
import { formatCurrency, formatDate, getErrorMessage, toForm, today } from '@/utils/helpers'
import { emptyPreAuth, preAuthApi } from './preAuthApi'

export default function PreAuthorizationFormPage() {
  const { id } = useParams()
  const [params] = useSearchParams()
  const navigate = useNavigate()
  const [form, setForm] = useState<PreAuthInput>({ ...emptyPreAuth, patientId: Number(params.get('patientId')) || '' })
  const [record, setRecord] = useState<PreAuthorization | null>(null)
  const [patients, setPatients] = useState<Patient[]>([])
  const [remarks, setRemarks] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    patientApi.getAll().then(setPatients).catch((e) => setError(getErrorMessage(e)))
    if (id) preAuthApi.getById(id).then((r) => { setRecord(r); setForm(toForm(emptyPreAuth, r)) }).catch((e) => setError(getErrorMessage(e)))
  }, [id])

  const set = (key: keyof PreAuthInput) => (e: ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) =>
    setForm({ ...form, [key]: e.target.value })

  const run = async (action: () => Promise<PreAuthorization>) => {
    setBusy(true)
    setError('')
    try {
      const result = await action()
      setRecord(result)
      navigate(`/pre-authorizations/${result.id}`, { replace: true })
    } catch (e) {
      setError(getErrorMessage(e))
    } finally {
      setBusy(false)
    }
  }

  const save = (submit: boolean) => (event: { preventDefault: () => void; currentTarget: HTMLButtonElement }) => {
    event.preventDefault()
    if (!event.currentTarget.form?.reportValidity()) return
    run(() => (id ? preAuthApi.update(id, form, submit) : preAuthApi.create(form, submit)))
  }

  const editable = !record || record.status === 'Draft'

  if (record && !editable) {
    const rows: [string, string][] = [
      ['Patient', `${record.patientName} (${record.patientCode})`],
      ['Insurance provider', record.insuranceProvider],
      ['Policy number', record.policyNumber],
      ['Diagnosis code', record.diagnosisCode],
      ['Procedure', `${record.procedureCode} ${record.procedureDescription}`],
      ['Requesting doctor', record.requestingDoctor],
      ['Planned date', formatDate(record.plannedDate)],
      ['Estimated cost', formatCurrency(record.estimatedCost)],
      ['Submitted', formatDate(record.submittedAt)],
      ['Decided', formatDate(record.decidedAt)],
      ['Notes', record.notes ?? '-'],
      ['Decision remarks', record.decisionRemarks ?? '-']
    ]
    return (
      <>
        <PageHeader title={record.referenceNumber} subtitle="Pre-authorization request" actions={<StatusBadge status={record.status} />} />
        <Alert message={error} />
        <section className="panel">
          <dl className="details">
            {rows.map(([label, value]) => <div key={label}><dt>{label}</dt><dd>{value}</dd></div>)}
          </dl>
        </section>
        {record.status === 'Submitted' && (
          <section className="panel">
            <h2>Record the insurer’s decision</h2>
            <p className="muted">Enter the outcome once the insurance provider responds.</p>
            <textarea rows={3} value={remarks} onChange={(e) => setRemarks(e.target.value)} placeholder="Remarks from the insurer" maxLength={500} />
            <div className="form-actions">
              <button className="button danger" disabled={busy} onClick={() => run(() => preAuthApi.decide(record.id, false, remarks))}>Mark denied</button>
              <button className="button primary" disabled={busy} onClick={() => run(() => preAuthApi.decide(record.id, true, remarks))}>Mark approved</button>
            </div>
          </section>
        )}
      </>
    )
  }

  return (
    <>
      <PageHeader title={record ? `Edit ${record.referenceNumber}` : 'New pre-authorization'}
        subtitle="Save as a draft or submit the request to the insurer."
        actions={record && <StatusBadge status={record.status} />} />
      <form className="panel form">
        <Alert message={error} />
        <h2>Patient and insurance</h2>
        <div className="form-grid">
          <Field label="Patient" required wide>
            <select value={form.patientId} onChange={set('patientId')} required>
              <option value="">Select a patient</option>
              {patients.map((p) => <option key={p.id} value={p.id}>{p.fullName} ({p.patientCode})</option>)}
            </select>
          </Field>
          <Field label="Insurance provider" value={form.insuranceProvider} onChange={set('insuranceProvider')} required maxLength={100} />
          <Field label="Policy number" value={form.policyNumber} onChange={set('policyNumber')} required maxLength={50} />
        </div>

        <h2>Treatment</h2>
        <div className="form-grid">
          <Field label="Diagnosis code (ICD-10)" value={form.diagnosisCode} onChange={set('diagnosisCode')} required maxLength={20} placeholder="K35.80" />
          <Field label="Procedure code" value={form.procedureCode} onChange={set('procedureCode')} required maxLength={20} placeholder="44970" />
          <Field label="Procedure description" value={form.procedureDescription} onChange={set('procedureDescription')} required maxLength={200} wide />
          <Field label="Requesting doctor" value={form.requestingDoctor} onChange={set('requestingDoctor')} required maxLength={100} />
          <Field label="Planned date" type="date" value={form.plannedDate} onChange={set('plannedDate')} min={today()} required />
          <Field label="Estimated cost (₹)" type="number" min={0} step="0.01" value={form.estimatedCost} onChange={set('estimatedCost')} required />
          <Field label="Notes" wide>
            <textarea rows={3} value={form.notes} onChange={set('notes')} maxLength={1000} />
          </Field>
        </div>

        <div className="form-actions">
          <button type="button" className="button ghost" onClick={() => navigate('/pre-authorizations')}>Cancel</button>
          <button className="button ghost" disabled={busy} onClick={save(false)}>Save draft</button>
          <button className="button primary" disabled={busy} onClick={save(true)}>Submit request</button>
        </div>
      </form>
    </>
  )
}
