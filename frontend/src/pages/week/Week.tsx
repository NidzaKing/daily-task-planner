import { useCallback, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import type { Task } from '../../api/types'
import theLogo from '../../assets/logo.png'
import DateFormatter from '../../components/DateFormatter/DateFormatter'
import { LanguageSwitcher } from '../../components/LanguageSwitcher/LanguageSwitcher'
import TaskModal from '../../components/TaskModal/TaskModal'
import { useTasksInRange } from '../../hooks/useTasksInRange'
import { addDays, endOfDay, startOfDay, startOfWeek } from '../../utils/dates'
import { overlapsDay } from '../../utils/tasks'
import './Week.css'

const DAY_KEYS = ['MON', 'TUE', 'WED', 'THU', 'FRI', 'SAT', 'SUN'] as const

const Week = () => {
  // Load the modal's texts together with the page, otherwise the first click suspends the whole page.
  const { t } = useTranslation(['week', 'taskModal'])

  const [weekStart, setWeekStart] = useState(() => startOfWeek(new Date()))
  const [selectedTask, setSelectedTask] = useState<Task | null>(null)
  const { tasks, isLoading, hasError } = useTasksInRange(weekStart, endOfDay(addDays(weekStart, 6)))

  const closeModal = useCallback(() => setSelectedTask(null), [])

  const today = startOfDay(new Date()).getTime()

  return (
    <div className="week-page">
      <div className="week-header">
        <img src={theLogo} alt="Logo" className="week-logo" />
        <h1 className="week-title">{t('title')}</h1>
        <div className="week-header-right">
          <LanguageSwitcher />
          <Link to="/tasks" className="week-back-link">
            ← {t('navigation.back')}
          </Link>
        </div>
      </div>

      <div className="week-navigation">
        <button onClick={() => setWeekStart(addDays(weekStart, -7))} aria-label={t('navigation.previous')}>
          ‹
        </button>
        <span className="week-range">
          <DateFormatter value={weekStart} showTime={false} /> –{' '}
          <DateFormatter value={addDays(weekStart, 6)} showTime={false} />
        </span>
        <button onClick={() => setWeekStart(addDays(weekStart, 7))} aria-label={t('navigation.next')}>
          ›
        </button>
        <button onClick={() => setWeekStart(startOfWeek(new Date()))}>{t('navigation.today')}</button>
      </div>

      <div className="week-status" role="status">
        {isLoading ? t('states.loading') : hasError && t('errors.load')}
      </div>

      <div className="week-grid">
        {DAY_KEYS.map((key, index) => {
          const day = addDays(weekStart, index)
          return (
            <div key={key} className="week-column">
              <div className={`week-day ${day.getTime() === today ? 'week-day--today' : ''}`}>
                <span>{t(`days.${key}`)}</span>
                <span className="week-day-number">{day.getDate()}</span>
              </div>
              <div className="week-tasks">
                {tasks
                  .filter((task) => overlapsDay(task, day))
                  .map((task) => (
                    <button key={task.id} className="week-task" onClick={() => setSelectedTask(task)}>
                      {task.isUrgent && (
                        <span role="img" aria-label={t('states.urgent')}>
                          ⚠️{' '}
                        </span>
                      )}
                      {task.title}
                    </button>
                  ))}
              </div>
            </div>
          )
        })}
      </div>

      {selectedTask && <TaskModal task={selectedTask} onClose={closeModal} />}
    </div>
  )
}

export default Week
