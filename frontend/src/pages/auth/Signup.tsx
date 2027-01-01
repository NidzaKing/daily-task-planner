import { useState, type ChangeEvent, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { register } from '../../api/auth'
import { ApiError } from '../../api/client'
import theLogo from '../../assets/logo.png'
import { useAuth } from '../../auth/useAuth'
import './Login.css'

const EMAIL_PATTERN = /^\S+@\S+\.\S+$/

type FormField = 'name' | 'lastName' | 'username' | 'email' | 'password'

const Signup = () => {
  const { t } = useTranslation('signup')
  const { signIn } = useAuth()

  const [form, setForm] = useState<Record<FormField, string>>({
    name: '',
    lastName: '',
    username: '',
    email: '',
    password: '',
  })
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  const handleChange = (field: FormField) => (e: ChangeEvent<HTMLInputElement>) =>
    setForm((previous) => ({ ...previous, [field]: e.target.value }))

  async function handleSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setError('')
    setSuccess('')

    const name = form.name.trim()
    const lastName = form.lastName.trim()
    const username = form.username.trim()
    const email = form.email.trim()
    const { password } = form

    if (!name || !lastName || !username || !email || !password) {
      setError(t('errors.required'))
      return
    }
    if (!EMAIL_PATTERN.test(email)) {
      setError(t('errors.invalidEmail'))
      return
    }
    if (password.length < 6) {
      setError(t('errors.passwordLength'))
      return
    }

    setIsLoading(true)
    try {
      await register({ name, lastName, username, email, password })
      setSuccess(t('success.registration'))
      // Odmah prijavljujemo novog korisnika; GuestRoute ga prebacuje na /tasks.
      await signIn({ username, password })
    } catch (err) {
      setSuccess('')
      if (err instanceof ApiError && err.status === 409) {
        setError(t('errors.conflict'))
      } else if (err instanceof ApiError && err.status === 0) {
        setError(t('errors.network'))
      } else {
        setError(t('errors.registrationFailed'))
      }
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <div className="signup-container">
      <img src={theLogo} alt="Logo" className="logo" />
      <h1 className="signup-header">{t('title')}</h1>

      {error && <div className="alert alert-error">{error}</div>}
      {success && <div className="alert alert-success">{success}</div>}

      <form className="signup-form" onSubmit={handleSubmit}>
        <div className="form-group">
          <input
            type="text"
            id="name"
            placeholder={t('form.name')}
            className="form-input"
            value={form.name}
            onChange={handleChange('name')}
          />
        </div>
        <div className="form-group">
          <input
            type="text"
            id="lastname"
            placeholder={t('form.lastName')}
            className="form-input"
            value={form.lastName}
            onChange={handleChange('lastName')}
          />
        </div>
        <div className="form-group">
          <input
            type="text"
            id="username"
            placeholder={t('form.username')}
            className="form-input"
            value={form.username}
            onChange={handleChange('username')}
          />
        </div>
        <div className="form-group">
          <input
            type="email"
            id="email"
            placeholder={t('form.email')}
            className="form-input"
            value={form.email}
            onChange={handleChange('email')}
          />
        </div>
        <div className="form-group">
          <input
            type="password"
            id="password"
            placeholder={t('form.password')}
            className="form-input"
            value={form.password}
            onChange={handleChange('password')}
          />
        </div>

        <button type="submit" className="signup-button" disabled={isLoading}>
          {isLoading ? t('loading') : t('form.submit')}
        </button>
      </form>

      <p className="login-link">
        {t('form.loginLink')} <Link to="/login">{t('form.loginHere')}</Link>
      </p>
    </div>
  )
}

export default Signup