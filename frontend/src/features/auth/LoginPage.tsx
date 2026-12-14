import { useState, type FormEvent } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import Alert from '@/components/Alert'
import Field from '@/components/Field'
import { useAuth } from '@/context/AuthContext'
import { getErrorMessage } from '@/utils/helpers'

const demoAccounts = [
  { label: 'Front desk', email: 'frontdesk@carepoint.com' },
  { label: 'Admin', email: 'admin@carepoint.com' },
  { label: 'Doctor', email: 'doctor@carepoint.com' },
  { label: 'Patient', email: 'patient@carepoint.com' }
]

export default function LoginPage() {
  const { user, login } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  if (user) return <Navigate to="/" replace />

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setLoading(true)
    setError('')
    try {
      await login(email, password)
      navigate('/')
    } catch (e) {
      setError(getErrorMessage(e))
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="login">
      <section className="login-intro">
        <div className="brand">
          <span className="brand-mark">+</span>
          CarePoint
        </div>
        <div>
          <h1>Every visit starts at the front desk.</h1>
          <p>Register patients, keep their details current and get insurance approval before treatment, all in one place.</p>
        </div>
      </section>

      <section className="login-form">
        <form onSubmit={submit}>
          <h2>Sign in</h2>
          <p className="muted">Use your hospital account.</p>
          <Alert message={error} />
          <Field label="Email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} required autoFocus />
          <Field label="Password" type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
          <button className="button primary full" disabled={loading}>
            {loading ? 'Signing in' : 'Sign in'}
          </button>
          <div className="demo">
            <span>Demo accounts, password Password@123</span>
            <div>
              {demoAccounts.map((account) => (
                <button type="button" key={account.email} className="chip"
                  onClick={() => { setEmail(account.email); setPassword('Password@123') }}>
                  {account.label}
                </button>
              ))}
            </div>
          </div>
        </form>
      </section>
    </div>
  )
}
