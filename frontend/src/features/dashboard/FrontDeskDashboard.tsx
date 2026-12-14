import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import Alert from '@/components/Alert'
import Loader from '@/components/Loader'
import PageHeader from '@/components/PageHeader'
import StatusBadge from '@/components/StatusBadge'
import { useAuth } from '@/context/AuthContext'
import type { DashboardStats, PreAuthStatus } from '@/types'
import { formatDate, getErrorMessage } from '@/utils/helpers'
import { getFrontDeskStats } from './dashboardApi'

const statuses: PreAuthStatus[] = ['Draft', 'Submitted', 'Approved', 'Denied']

export default function FrontDeskDashboard() {
  const { user } = useAuth()
  const navigate = useNavigate()
  const [stats, setStats] = useState<DashboardStats | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    getFrontDeskStats().then(setStats).catch((e) => setError(getErrorMessage(e)))
  }, [])

  const peak = Math.max(1, ...(stats?.lastSevenDays.map((d) => d.count) ?? []))
  const dateLabel = new Date().toLocaleDateString('en-IN', { weekday: 'long', day: 'numeric', month: 'long' })

  return (
    <>
      <PageHeader title={`Good day, ${user?.fullName.split(' ')[0]}`} subtitle={dateLabel}
        actions={<Link to="/patients/new" className="button primary">Register patient</Link>} />
      <Alert message={error} />
      {!stats && !error && <Loader />}
      {stats && (
        <>
          <section className="metrics">
            <div><strong>{stats.totalPatients}</strong><span>Total patients</span></div>
            <div><strong>{stats.registeredToday}</strong><span>Registered today</span></div>
            <div><strong>{stats.registeredThisWeek}</strong><span>Last 7 days</span></div>
            <div><strong>{stats.aiRegistrations}</strong><span>Registered with AI</span></div>
          </section>

          <div className="grid-2">
            <section className="panel">
              <h2>Registrations this week</h2>
              <div className="bars">
                {stats.lastSevenDays.map((day) => (
                  <div key={day.date} className="bar" title={`${day.count} on ${formatDate(day.date)}`}>
                    <span>{day.count}</span>
                    <div style={{ height: `${(day.count / peak) * 100}%` }} />
                    <small>{new Date(day.date).toLocaleDateString('en-IN', { weekday: 'short' })}</small>
                  </div>
                ))}
              </div>
            </section>

            <section className="panel">
              <div className="panel-head">
                <h2>Pre-authorizations</h2>
                <Link to="/pre-authorizations">View all</Link>
              </div>
              <ul className="status-list">
                {statuses.map((status) => (
                  <li key={status}>
                    <StatusBadge status={status} />
                    <strong>{stats.preAuthorizationsByStatus[status]}</strong>
                  </li>
                ))}
              </ul>
              <h3>Gender split</h3>
              <ul className="status-list compact">
                {Object.entries(stats.genderSplit).map(([gender, count]) => (
                  <li key={gender}><span>{gender}</span><strong>{count}</strong></li>
                ))}
              </ul>
            </section>
          </div>

          <section className="panel">
            <div className="panel-head">
              <h2>Recent registrations</h2>
              <Link to="/patients">All patients</Link>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr><th>Patient</th><th>Code</th><th>Age</th><th>Phone</th><th>Source</th><th>Registered</th></tr>
                </thead>
                <tbody>
                  {stats.recentPatients.map((p) => (
                    <tr key={p.id} onClick={() => navigate(`/patients/${p.id}`)}>
                      <td><strong>{p.fullName}</strong></td>
                      <td>{p.patientCode}</td>
                      <td>{p.age} yrs, {p.gender}</td>
                      <td>{p.phone}</td>
                      <td><StatusBadge status={p.source} /></td>
                      <td>{formatDate(p.createdAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </section>
        </>
      )}
    </>
  )
}
