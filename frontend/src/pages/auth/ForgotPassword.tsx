import { useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { requestPasswordReset } from '../../api/auth'
import { ApiError } from '../../api/client'
import theLogo from '../../assets/logo.png'
import './Signup.css'

const ForgotPassword = () => {
  const { t } = useTranslation('forgotPassword')

  const [email, setEmail] = useState('')
  const [message, setMessage] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function handleSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setMessage('')
    setIsLoading(true)

    try {
      await requestPasswordReset(email.trim())
      setMessage(t('messages.success'))
    } catch (err) {
      setMessage(
        err instanceof ApiError && err.status === 0 ? t('messages.genericError') : t('messages.error'),
      )
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <div className="page login-background">
      <div className="login-container">
        <img src={theLogo} alt="Logo" className="logo" />
        <h1 className="login-header">{t('title')}</h1>

        <form className="login-form" onSubmit={handleSubmit}>
          <div className="form-group">
            <input
              type="email"
              placeholder={t('emailPlaceholder')}
              className="form-input"
              required
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>

          <button type="submit" className="login-button" disabled={isLoading}>
            {t('submitButton')}
          </button>
        </form>

        {message && <p className="message">{message}</p>}

        <p className="signup-link">
          {t('rememberPassword')} <Link to="/login">{t('loginLink')}</Link>
        </p>
      </div>
    </div>
  )
}

export default ForgotPassword