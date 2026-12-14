import PageHeader from '@/components/PageHeader'
import { roleLabels } from '@/config/navigation'
import type { AuthUser } from '@/types'

export default function RoleHome({ user }: { user: AuthUser }) {
  return (
    <>
      <PageHeader title={`Welcome, ${user.fullName}`} subtitle={`Signed in as ${roleLabels[user.role].toLowerCase()}`} />
      <section className="panel empty">
        <h2>Your workspace is being prepared</h2>
        <p>Features for the {roleLabels[user.role].toLowerCase()} role will appear here as they are released.</p>
      </section>
    </>
  )
}
