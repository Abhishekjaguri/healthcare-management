import { useEffect, useState } from 'react'
import { Search } from 'lucide-react'
import { Link, useNavigate } from 'react-router-dom'
import Alert from '@/components/Alert'
import Loader from '@/components/Loader'
import PageHeader from '@/components/PageHeader'
import StatusBadge from '@/components/StatusBadge'
import type { Patient } from '@/types'
import { formatDate, getErrorMessage } from '@/utils/helpers'
import { patientApi } from './patientApi'

export default function PatientsPage() {
  const navigate = useNavigate()
  const [search, setSearch] = useState('')
  const [patients, setPatients] = useState<Patient[] | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    const timer = setTimeout(() => patientApi.getAll(search).then(setPatients).catch((e) => setError(getErrorMessage(e))), 300)
    return () => clearTimeout(timer)
  }, [search])

  return (
    <>
      <PageHeader title="Patients" subtitle="Search and manage patient demographics."
        actions={<Link to="/patients/new" className="button primary">Register patient</Link>} />
      <Alert message={error} />
      <section className="panel">
        <label className="search">
          <Search size={18} />
          <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Search by name, patient code or phone" aria-label="Search patients" />
        </label>
        {!patients && !error && <Loader />}
        {patients?.length === 0 && <p className="empty">No patients match “{search}”. Check the spelling or register a new patient.</p>}
        {!!patients?.length && (
          <div className="table-wrap">
            <table>
              <thead>
                <tr><th>Patient</th><th>Code</th><th>Age</th><th>Phone</th><th>City</th><th>Source</th><th>Registered</th></tr>
              </thead>
              <tbody>
                {patients.map((p) => (
                  <tr key={p.id} onClick={() => navigate(`/patients/${p.id}`)}>
                    <td><strong>{p.fullName}</strong></td>
                    <td>{p.patientCode}</td>
                    <td>{p.age} yrs, {p.gender}</td>
                    <td>{p.phone}</td>
                    <td>{p.city}</td>
                    <td><StatusBadge status={p.source} /></td>
                    <td>{formatDate(p.createdAt)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </>
  )
}
