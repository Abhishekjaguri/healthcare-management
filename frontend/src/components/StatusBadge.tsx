export default function StatusBadge({ status }: { status: string }) {
  return <span className={`badge badge-${status.toLowerCase()}`}>{status === 'Ai' ? 'AI' : status}</span>
}
