import { useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { ApiError } from '../../api/client'
import theLogo from '../../assets/logo.png'
import { useAuth } from '../../auth/useAuth'
import './Login.css'

const Login = () => {
  const { t } = useTranslation('login')
  const { signIn } = useAuth()

  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function handleSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setError('')

    if (!username.trim() || !password) {
      setError(t('errors.required'))
      return
    }

    setIsLoading(true)
    try {
      await signIn({ username: username.trim(), password })
      // Čim se pojavi sesija, GuestRoute sam prebacuje na /tasks.
    } catch (err) {
      if (err instanceof ApiError && err.status === 401) {
        setError(t('errors.invalidCredentials'))
      } else if (err instanceof ApiError && err.status === 0) {
        setError(t('errors.network'))
      } else {
        setError(t('errors.generic'))
      }
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <div className="page login-background">
      <div className="login-container">
        <img src={theLogo} alt="Logo" className="logo" />
        <h1 className="login-header">{t('title')}</h1>

        {error && <div className="alert alert-error">{error}</div>}

        <form className="login-form" onSubmit={handleSubmit}>
          <div className="form-group">
            <input
              type="text"
              placeholder={t('username')}
              className="form-input"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
            />
          </div>
          <div className="form-group">
            <input
              type="password"
              placeholder={t('password')}
              className="form-input"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
          </div>

          <p className="forgot-password">
            <Link to="/forgot-password">{t('forgotPassword')}</Link>
          </p>

          <button type="submit" className="login-button" disabled={isLoading}>
            {isLoading ? t('loading') : t('submit')}
          </button>
        </form>

        <p className="signup-link">
          {t('noAccount')} <Link to="/signup">{t('signUp')}</Link>
        </p>
      </div>
    </div>
  )
}

export default Login