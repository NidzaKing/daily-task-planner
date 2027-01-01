import { useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate } from 'react-router-dom'
import { createTask } from '../../api/tasks'
import Header from '../../components/Header/Header'
import { toLocalDateTime } from '../../utils/dates'
import './AddTask.css'

interface FormState {
  title: string
  startDate: string
  startTime: string
  endDate: string
  endTime: string
  isUrgent: boolean
  description: string
}

const INITIAL_FORM: FormState = {
  title: '',
  startDate: '',
  startTime: '',
  endDate: '',
  endTime: '',
  isUrgent: false,
  description: '',
}

const AddTask = () => {
  const { t } = useTranslation('addTask')
  const navigate = useNavigate()

  const [form, setForm] = useState<FormState>(INITIAL_FORM)
  const [errorKey, setErrorKey] = useState<'createFailed' | 'endBeforeStart' | null>(null)
  const [isSaving, setIsSaving] = useState(false)

  const update = <K extends keyof FormState>(field: K, value: FormState[K]) =>
    setForm((previous) => ({ ...previous, [field]: value }))

  async function handleSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErrorKey(null)

    const start = new Date(`${form.startDate}T${form.startTime}`)
    const end = form.endDate ? new Date(`${form.endDate}T${form.endTime}`) : start

    if (end < start) {
      setErrorKey('endBeforeStart')
      return
    }

    setIsSaving(true)
    try {
      await createTask({
        title: form.title.trim(),
        description: form.description.trim() || null,
        startDate: toLocalDateTime(start),
        endDate: toLocalDateTime(end),
        isUrgent: form.isUrgent,
      })
      navigate('/tasks')
    } catch {
      setErrorKey('createFailed')
      setIsSaving(false)
    }
  }

  return (
    <div className="main-container">
      <Header />
      <div className="wrapper">
        <div className="card">
          <form className="form" onSubmit={handleSubmit}>
            <h2 className="title">{t('title')}</h2>
            <p className="subtitle">{t('subtitle')}</p>

            {errorKey && (
              <div className="alert alert-error" role="alert">
                {t(`errors.${errorKey}`)}
              </div>
            )}

            <div className="inputGroup">
              <span className="numCircle">1</span>
              <input
                type="text"
                placeholder={t('inputs.title')}
                className="input"
                value={form.title}
                onChange={(e) => update('title', e.target.value)}
                required
              />
            </div>

            <div className="date-label-container">
              <label>{t('inputs.startDate')}</label>
            </div>

            <div className="inputGroup">
              <span className="numCircle">2</span>
              <input
                type="date"
                className="input"
                value={form.startDate}
                onChange={(e) => update('startDate', e.target.value)}
                required
              />
              <input
                type="time"
                className="input"
                value={form.startTime}
                onChange={(e) => update('startTime', e.target.value)}
                required
              />
            </div>

            <div className="date-label-container">
              <label>{t('inputs.endDate')}</label>
            </div>

            <div className="inputGroup">
              <span className="numCircle">3</span>
              <input
                type="date"
                className="input"
                value={form.endDate}
                onChange={(e) => update('endDate', e.target.value)}
              />
              <input
                type="time"
                className="input"
                value={form.endTime}
                onChange={(e) => update('endTime', e.target.value)}
                required={form.endDate !== ''}
              />
            </div>

            <div className="inputGroup">
              <span className="numCircle">4</span>
              <label className="checkboxLabel">
                <input
                  type="checkbox"
                  checked={form.isUrgent}
                  onChange={(e) => update('isUrgent', e.target.checked)}
                />
                <span className="is-urgent">{t('inputs.urgent')}</span>
              </label>
            </div>

            <div className="inputGroup">
              <span className="numCircle">5</span>
              <textarea
                placeholder={t('inputs.description')}
                className="input add-task-description"
                value={form.description}
                onChange={(e) => update('description', e.target.value)}
                rows={4}
              />
            </div>

            <div className="buttonGroup">
              <button type="submit" className="addBtn" disabled={isSaving}>
                {isSaving ? t('buttons.saving') : t('buttons.newTask')}
              </button>
              <Link to="/tasks" style={{ textDecoration: 'none' }}>
                <button type="button" className="cancelBtn">
                  {t('buttons.cancel')}
                </button>
              </Link>
            </div>
          </form>
        </div>
      </div>
    </div>
  )
}

export default AddTask