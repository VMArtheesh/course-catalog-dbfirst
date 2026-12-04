import { useState } from 'react'
import { register } from './api.js'

export default function RegisterForm({ onRegistered, onCancel }) {
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    setBusy(true)

    const account = Object.fromEntries(new FormData(event.currentTarget))

    try {
      await register(account)
    } catch (requestError) {
      setError(
        requestError.response?.status === 409
          ? 'That email is already registered.'
          : 'Could not create the account. Check your details and try again.',
      )
      setBusy(false)
      return
    }

    onRegistered(account.email)
  }

  return (
    <form onSubmit={handleSubmit}>
      <h2>Create an account</h2>
      {error && <p role="alert">{error}</p>}

      <label>
        Name
        <input name="name" maxLength={100} required />
      </label>

      <label>
        Date of birth
        <input name="dateOfBirth" type="date" required />
      </label>

      <label>
        Designation
        <select name="designation" defaultValue="Student" required>
          <option value="Student">Student</option>
          <option value="Teacher">Teacher</option>
        </select>
      </label>

      <label>
        Email
        <input name="email" type="email" autoComplete="email"
          maxLength={254} required />
      </label>

      <label>
        Password
        <input name="password" type="password" autoComplete="new-password"
          minLength={8} maxLength={128} required />
      </label>

      <button type="submit" disabled={busy}>
        {busy ? 'Registering…' : 'Register'}
      </button>
      <button type="button" onClick={onCancel} disabled={busy}>
        Back to sign in
      </button>
    </form>
  )
}