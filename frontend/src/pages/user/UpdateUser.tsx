import { useEffect, useState, type ChangeEvent, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { useNavigate } from 'react-router-dom'
import { ApiError } from '../../api/client'
import { getCurrentUser, updateUser } from '../../api/users'
import avatarIcon from '../../assets/avatar-icon.png'
import theLogo from '../../assets/logo.png'
import './UpdateUser.css'

const EMAIL_PATTERN = /^\S+@\S+\.\S+$/

type FormField = 'name' | 'lastName' | 'username' | 'email'

const UpdateUser = () => {
  const navigate = useNavigate()
  const { t } = useTranslation('userProfile')

  const [userId, setUserId] = useState<number | null>(null)
  const [form, setForm] = useState<Record<FormField, string>>({
    name: '',
    lastName: '',
    username: '',
    email: '',
  })
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [errorKey, setErrorKey] = useState<string | null>(null)

  useEffect(() => {
    let cancelled = false

    getCurrentUser()
      .then((user) => {
        if (!cancelled) {
          setUserId(user.id)
          setForm({
            name: user.name ?? '',
            lastName: user.lastName ?? '',
            username: user.username,
            email: user.email,
          })
        }
      })
      .catch(() => {
        if (!cancelled) {
          setErrorKey('messages.error')
        }
      })
      .finally(() => {
        if (!cancelled) {
          setIsLoading(false)
        }
      })

    return () => {
      cancelled = true
    }
  }, [])

  const handleChange = (field: FormField) => (e: ChangeEvent<HTMLInputElement>) =>
    setForm((previous) => ({ ...previous, [field]: e.target.value }))

  async function handleSave(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (userId === null) {
      return
    }

    const username = form.username.trim()
    const email = form.email.trim()

    if (!username || !email) {
      setErrorKey('update.errors.required')
      return
    }
    if (!EMAIL_PATTERN.test(email)) {
      setErrorKey('update.errors.invalidEmail')
      return
    }

    setIsSaving(true)
    setErrorKey(null)
    try {
      await updateUser(userId, {
        name: form.name.trim() || null,
        lastName: form.lastName.trim() || null,
        username,
        email,
      })
      navigate('/user')
    } catch (err) {
      setErrorKey(
        err instanceof ApiError && err.status === 409
          ? 'update.errors.conflict'
          : 'update.errors.generic',
      )
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return <div>{t('messages.loading')}</div>
  }

  return (
    <div>
      <img src={theLogo} alt="Logo" className="logo" />
      <div className="back-button" onClick={() => navigate('/user')}>
        {t('update.backToProfile')}
      </div>

      <form className="user-container" onSubmit={handleSave}>
        <h1 className="user-header">{t('update.title')}</h1>
        <img src={avatarIcon} alt="User avatar" className="avatar-icon" />

        {errorKey && <div style={{ color: 'red', marginBottom: 10 }}>{t(errorKey)}</div>}

        <div className="form-grid">
          <div className="form-column">
            <div className="form-group">
              <input
                type="text"
                value={form.name}
                onChange={handleChange('name')}
                placeholder={t('form.name')}
              />
            </div>
            <div className="form-group">
              <input
                type="text"
                value={form.lastName}
                onChange={handleChange('lastName')}
                placeholder={t('form.lastName')}
              />
            </div>
          </div>

          <div className="form-column">
            <div className="form-group">
              <input
                type="email"
                value={form.email}
                onChange={handleChange('email')}
                placeholder={t('form.email')}
              />
            </div>
            <div className="form-group">
              <input
                type="text"
                value={form.username}
                onChange={handleChange('username')}
                placeholder={t('form.username')}
              />
            </div>
          </div>
        </div>

        <button type="submit" className="save-button" disabled={isSaving}>
          {isSaving ? t('buttons.saving') : t('buttons.save')}
        </button>
      </form>
    </div>
  )
}

export default UpdateUser