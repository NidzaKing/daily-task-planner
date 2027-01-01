import { useTranslation } from 'react-i18next'
import { FiLogOut } from 'react-icons/fi'
import { useAuth } from '../../auth/useAuth'
import './LogoutButton.css'

const LogoutButton = () => {
  const { t } = useTranslation('logoutButton')
  const { signOut } = useAuth()

  return (
    <button onClick={() => void signOut()} className="logout-button" aria-label={t('ariaLabel')}>
      <span>{t('button')}</span>
      <FiLogOut className="logout-icon" />
    </button>
  )
}

export default LogoutButton