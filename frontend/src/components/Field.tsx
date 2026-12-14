import type { InputHTMLAttributes, ReactNode } from 'react'

interface FieldProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string
  children?: ReactNode
  wide?: boolean
}

export default function Field({ label, children, wide, ...input }: FieldProps) {
  return (
    <label className={wide ? 'field wide' : 'field'}>
      <span>
        {label}
        {input.required && <em> *</em>}
      </span>
      {children ?? <input {...input} />}
    </label>
  )
}
