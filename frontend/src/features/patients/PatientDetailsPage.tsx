import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import Alert from '@/components/Alert'
import Loader from '@/components/Loader'
import PageHeader from '@/components/PageHeader'
import StatusBadge from '@/components/StatusBadge'
import type { Patient } from '@/types'
import { formatDate, getErrorMessage } from '@/utils/helpers'
import { patientApi } from './patientApi'

export default function PatientDetailsPage() {
  const { id = '' } = useParams()
  const [patient, setPatient] = useState<Patient | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    patientApi.getById(id).then(setPatient).catch((e) => setError(getErrorMessage(e)))
  }, [id])

  if (error) return <Alert message={error} />
  if (!patient) return <Loader />

  const details: [string, string | number | null][] = [
    ['Date of birth', formatDate(patient.dateOfBirth)],
    ['Age', patient.age],
    ['Gender', patient.gender],
    ['Phone', patient.phone],
    ['Email', patient.email],
    ['Address', `${patient.addressLine}, ${patient.city}, ${patient.state} ${patient.postalCode}`],
    ['Emergency contact', patient.emergencyContactName],
    ['Emergency phone', patient.emergencyContactPhone],
    ['Registered', formatDate(patient.createdAt)]
  ]

  return (
    <>
      <PageHeader title={patient.fullName} subtitle={`Patient code ${patient.patientCode}`}
        actions={
          <>
            <Link to={`/patients/${patient.id}/edit`} className="button ghost">Edit details</Link>
            <Link to={`/pre-authorizations/new?patientId=${patient.id}`} className="button primary">Start pre-authorization</Link>
          </>
        } />
      <section className="panel">
        <div className="panel-head">
          <h2>Demographics</h2>
          <StatusBadge status={patient.source} />
        </div>
        <dl className="details">
          {details.map(([label, value]) => (
            <div key={label}><dt>{label}</dt><dd>{value || '-'}</dd></div>
          ))}
        </dl>
      </section>
    </>
  )
}
