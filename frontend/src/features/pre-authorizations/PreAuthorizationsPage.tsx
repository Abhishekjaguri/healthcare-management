import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Alert from '@/components/Alert'
import Loader from '@/components/Loader'
import PageHeader from '@/components/PageHeader'
import StatusBadge from '@/components/StatusBadge'
import type { PreAuthorization, PreAuthStatus } from '@/types'
import { formatCurrency, formatDate, getErrorMessage } from '@/utils/helpers'
import { preAuthApi } from './preAuthApi'

const filters: (PreAuthStatus | undefined)[] = [undefined, 'Draft', 'Submitted', 'Approved', 'Denied']

export default function PreAuthorizationsPage() {
  const navigate = useNavigate()
  const [status, setStatus] = useState<PreAuthStatus>()
  const [items, setItems] = useState<PreAuthorization[] | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    setItems(null)
    preAuthApi.getAll(status).then(setItems).catch((e) => setError(getErrorMessage(e)))
  }, [status])

  return (
    <>
      <PageHeader title="Pre-authorizations" subtitle="Insurance approval requests for planned treatment."
        actions={<Link to="/pre-authorizations/new" className="button primary">New request</Link>} />
      <Alert message={error} />
      <div className="tabs" role="tablist">
        {filters.map((f) => (
          <button key={f ?? 'all'} type="button" role="tab" aria-selected={status === f} onClick={() => setStatus(f)}>{f ?? 'All'}</button>
        ))}
      </div>
      <section className="panel">
        {!items && !error && <Loader />}
        {items?.length === 0 && <p className="empty">No requests here yet. Start one from a patient’s record or with New request.</p>}
        {!!items?.length && (
          <div className="table-wrap">
            <table>
              <thead>
                <tr><th>Reference</th><th>Patient</th><th>Procedure</th><th>Insurer</th><th>Planned</th><th>Estimate</th><th>Status</th></tr>
              </thead>
              <tbody>
                {items.map((item) => (
                  <tr key={item.id} onClick={() => navigate(`/pre-authorizations/${item.id}`)}>
                    <td>{item.referenceNumber}</td>
                    <td><strong>{item.patientName}</strong></td>
                    <td>{item.procedureDescription}</td>
                    <td>{item.insuranceProvider}</td>
                    <td>{formatDate(item.plannedDate)}</td>
                    <td className="num">{formatCurrency(item.estimatedCost)}</td>
                    <td><StatusBadge status={item.status} /></td>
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
