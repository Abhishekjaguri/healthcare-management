export default function Alert({ message, tone = 'error' }: { message: string; tone?: 'error' | 'info' }) {
  return message ? <div className={`alert alert-${tone}`} role={tone === 'error' ? 'alert' : 'status'}>{message}</div> : null
}
