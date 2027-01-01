import i18n from 'i18next'
import Backend from 'i18next-http-backend'
import { initReactI18next } from 'react-i18next'

const STORAGE_KEY = 'language'
const SUPPORTED_LANGUAGES = ['en', 'sr']

const savedLanguage = localStorage.getItem(STORAGE_KEY)

i18n
  .use(Backend)
  .use(initReactI18next)
  .init({
    lng: savedLanguage && SUPPORTED_LANGUAGES.includes(savedLanguage) ? savedLanguage : 'en',
    supportedLngs: SUPPORTED_LANGUAGES,
    fallbackLng: 'en',
    ns: [],
    defaultNS: false,
    interpolation: { escapeValue: false },
    backend: { loadPath: '/locales/{{lng}}/{{ns}}.json' },
  })

i18n.on('languageChanged', (language) => {
  localStorage.setItem(STORAGE_KEY, language)
  document.documentElement.lang = language
})

export default i18n