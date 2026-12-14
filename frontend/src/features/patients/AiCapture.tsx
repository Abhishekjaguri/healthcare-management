import { useState } from 'react'
import { ImageUp, Sparkles } from 'lucide-react'
import Alert from '@/components/Alert'
import type { PatientInput } from '@/types'
import { readAsBase64 } from '@/utils/file'
import { getErrorMessage } from '@/utils/helpers'
import { patientApi } from './patientApi'

export default function AiCapture({ onExtracted }: { onExtracted: (data: Partial<PatientInput>) => void }) {
  const [text, setText] = useState('')
  const [file, setFile] = useState<File | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const extract = async () => {
    setLoading(true)
    setError('')
    try {
      const imageBase64 = file ? await readAsBase64(file) : undefined
      onExtracted(await patientApi.extract({ text, imageBase64, imageMediaType: file?.type }))
    } catch (e) {
      setError(getErrorMessage(e))
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="panel ai-panel">
      <h2>Fill the form with AI</h2>
      <p className="muted">Paste the patient’s details or upload a photo of an ID or insurance card. The form below fills in for you to review.</p>
      <Alert message={error} />
      <textarea rows={5} value={text} onChange={(e) => setText(e.target.value)}
        placeholder={'Name: Riya Kapoor\nDOB: 14/02/1995\nGender: Female\nMobile: 98765 43210\nCity: Dehradun'} />
      <div className="ai-actions">
        <label className="button ghost">
          <ImageUp size={16} />
          {file ? file.name : 'Upload image'}
          <input type="file" accept="image/png,image/jpeg,image/webp" hidden onChange={(e) => setFile(e.target.files?.[0] ?? null)} />
        </label>
        <button type="button" className="button primary" onClick={extract} disabled={loading || (!text.trim() && !file)}>
          <Sparkles size={16} />
          {loading ? 'Reading details' : 'Extract details'}
        </button>
      </div>
    </section>
  )
}
