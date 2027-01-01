import type { ChangeEvent, ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { FiChevronDown } from 'react-icons/fi'
import { GB, RS } from 'country-flag-icons/react/3x2'
import './LanguageSwitcher.css'

interface LanguageOption {
  code: string
  name: string
  icon: ReactNode
}

const LANGUAGE_OPTIONS: LanguageOption[] = [
  { code: 'en', name: 'English', icon: <GB title="English" className="flag-icon" /> },
  { code: 'sr', name: 'Srpski', icon: <RS title="Srpski" className="flag-icon" /> },
]

export const LanguageSwitcher = () => {
  const { i18n } = useTranslation()

  const handleChange = (e: ChangeEvent<HTMLSelectElement>) => {
    void i18n.changeLanguage(e.target.value)
  }

  const current = LANGUAGE_OPTIONS.find((lang) => lang.code === i18n.language) ?? LANGUAGE_OPTIONS[0]

  return (
    <div className="language-switcher-container">
      <div className="current-language">
        {current.icon}
        <span className="name">{current.name}</span>
        <FiChevronDown className="chevron" />
      </div>
      <select
        value={current.code}
        onChange={handleChange}
        className="language-select"
        aria-label="Select language"
      >
        {LANGUAGE_OPTIONS.map((lang) => (
          <option key={lang.code} value={lang.code}>
            {lang.name}
          </option>
        ))}
      </select>
    </div>
  )
}