import { useState, type FormEvent } from 'react'
import { Github, X } from 'lucide-react'

type Props = { apiUrl: string; onClose: () => void; onSuccess: (label: string) => void }

export default function AuthModal({ apiUrl, onClose, onSuccess }: Props) {
  const [register, setRegister] = useState(false)
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function submit(e: FormEvent) {
    e.preventDefault(); setBusy(true); setError('')
    try {
      const res = await fetch(`${apiUrl}${register ? '/auth/reg' : '/auth/login'}`, {
        method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(register ? { name, email, password } : { email, password }),
      })
      if (!res.ok) {
        const body = await res.json().catch(() => null)
        throw new Error(body?.error ?? `Request failed (${res.status})`)
      }
      onSuccess(name || email.split('@')[0])
    } catch (err) { setError(err instanceof Error ? err.message : 'Could not reach the server.') }
    finally { setBusy(false) }
  }

  return <div className="modal-backdrop" onClick={onClose} onKeyDown={e => e.key === 'Escape' && onClose()}>
    <div className="auth-modal" role="dialog" aria-modal="true" aria-label={register ? 'Create account' : 'Sign in'} onClick={e => e.stopPropagation()}>
      <button className="modal-close icon-btn" onClick={onClose} aria-label="Close"><X size={18}/></button>
      <h2>{register ? 'Create account' : 'Sign in'}</h2>
      <form onSubmit={submit}>
        {register && <label className="form-field">Name<input required autoFocus value={name} onChange={e => setName(e.target.value)} maxLength={100}/></label>}
        <label className="form-field">Email<input required type="email" value={email} onChange={e => setEmail(e.target.value)} maxLength={200}/></label>
        <label className="form-field">Password<input required type="password" value={password} onChange={e => setPassword(e.target.value)} minLength={register ? 8 : undefined}/></label>
        {register && <small className="password-hint">At least 8 characters with upper and lower case letters, a number and a symbol.</small>}
        {error && <div className="auth-message error" role="alert">{error}</div>}
        <button className="primary-btn full-btn" disabled={busy}>{busy ? 'Please wait…' : register ? 'Create account' : 'Sign in'}</button>
      </form>
      <div className="oauth">
        <a href={`${apiUrl}/auth/google`}><svg width="17" height="17" viewBox="0 0 48 48" aria-hidden="true"><path fill="#EA4335" d="M24 9.5c3.5 0 6.6 1.2 9.1 3.6l6.8-6.8C35.8 2.4 30.3 0 24 0 14.6 0 6.5 5.4 2.6 13.2l7.9 6.2C12.4 13.7 17.7 9.5 24 9.5z"/><path fill="#4285F4" d="M47 24.6c0-1.6-.2-3.1-.4-4.6H24v9h13c-.6 3-2.3 5.500-4.8 7.2l7.7 6C44.400 38 47 31.900 47 24.600z"/><path fill="#FBBC05" d="M10.500 28.600c-.5-1.500-.8-3-.8-4.600s.3-3.100.8-4.600l-7.9-6.200C1 16.500 0 20.100 0 24s1 7.500 2.6 10.800l7.9-6.200z"/><path fill="#34A853" d="M24 48c6.500 0 11.900-2.100 15.900-5.800l-7.7-6c-2.100 1.500-4.900 2.300-8.200 2.300-6.3 0-11.600-4.200-13.500-9.900l-7.9 6.200C6.500 42.600 14.600 48 24 48z"/></svg>Continue with Google</a>
        <a href={`${apiUrl}/auth/github`}><Github size={17}/>Continue with GitHub</a>
      </div>
      <div className="auth-switch">{register ? 'Already have an account?' : 'No account yet?'} <button onClick={() => { setRegister(!register); setError('') }}>{register ? 'Sign in' : 'Create account'}</button></div>
    </div>
  </div>
}
