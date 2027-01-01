import { useCallback, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import type { Task } from '../../api/types'
import { LanguageSwitcher } from '../../components/LanguageSwitcher/LanguageSwitcher'
import TaskModal from '../../components/TaskModal/TaskModal'
import { useTasksInRange } from '../../hooks/useTasksInRange'
import { endOfDay, startOfDay } from '../../utils/dates'
import { overlapsDay } from '../../utils/tasks'
import './Month.css'

const startOfMonth = (date: Date): Date => new Date(date.getFullYear(), date.getMonth(), 1)

const Month = () => {
  // Load the modal's texts together with the page, otherwise the first click suspends the whole page.
  const { t } = useTranslation(['month', 'taskModal'])

  const [monthStart, setMonthStart] = useState(() => startOfMonth(new Date()))
  const [selectedDay, setSelectedDay] = useState<Date | null>(null)
  const [selectedTask, setSelectedTask] = useState<Task | null>(null)

  const year = monthStart.getFullYear()
  const month = monthStart.getMonth()
  // Day 0 of the next month is the last day of this one (handles 28-31 days and leap years).
  const lastDay = new Date(year, month + 1, 0)
  // endOfDay matters: with midnight, tasks on the last day of the month would be missed.
  const { tasks, isLoading, hasError } = useTasksInRange(monthStart, endOfDay(lastDay))

  const closeModal = useCallback(() => setSelectedTask(null), [])

  const today = startOfDay(new Date())
  const days = Array.from({ length: lastDay.getDate() }, (_, index) => new Date(year, month, index + 1))
  // Empty cells before the 1st; the week starts on Monday, like in the week view.
  const leadingBlanks = (monthStart.getDay() + 6) % 7

  const tasksOn = (day: Date): Task[] => tasks.filter((task) => overlapsDay(task, day))

  const dateParts = (date: Date) => ({
    day: date.getDate(),
    month: t(`calendar.months.${date.getMonth()}`),
    year: date.getFullYear(),
  })

  function showMonth(date: Date) {
    setMonthStart(startOfMonth(date))
    setSelectedDay(null)
  }

  const selectedDayTasks = selectedDay ? tasksOn(selectedDay) : []

  return (
    <div className="month-page">
      <div className="month-top-bar">
        <LanguageSwitcher />
        <Link to="/tasks" className="month-back-link">
          ← {t('header.back')}
        </Link>
        <Link to="/user" className="month-avatar" aria-label={t('header.profile')}>
          <svg height="32" viewBox="0 0 24 24" width="32" fill="#a472d8">
            <circle cx="12" cy="8" r="4" />
            <path d="M12 14c-4 0-8 2-8 4v2h16v-2c0-2-4-4-8-4z" />
          </svg>
        </Link>
      </div>

      <div className="month-status" role="status">
        {isLoading ? t('states.loading') : hasError && t('errors.load')}
      </div>

      <div className="month-section">
        <div className="month-card">
          <div className="month-selected-date">
            {t('calendar.selectedDate', dateParts(selectedDay ?? today))}
          </div>
          <hr className="month-divider" />

          <div className="month-header">
            <button
              className="month-nav"
              onClick={() => showMonth(new Date(year, month - 1, 1))}
              aria-label={t('calendar.buttons.prev')}
            >
              ‹
            </button>
            <h1 className="month-title">{t('calendar.title', dateParts(monthStart))}</h1>
            <button
              className="month-nav"
              onClick={() => showMonth(new Date(year, month + 1, 1))}
              aria-label={t('calendar.buttons.next')}
            >
              ›
            </button>
          </div>

          <div className="month-grid">
            {Array.from({ length: 7 }, (_, index) => (
              <div key={`name-${index}`} className="month-day-name">
                {t(`calendar.daysShort.${index}`)}
              </div>
            ))}

            {Array.from({ length: leadingBlanks }, (_, index) => (
              <div key={`blank-${index}`} />
            ))}

            {days.map((day) => {
              const dayTasks = tasksOn(day)
              const classes = ['month-day']
              if (day.getTime() === today.getTime()) classes.push('month-day--today')
              if (day.getTime() === selectedDay?.getTime()) classes.push('month-day--selected')
              if (dayTasks.length > 0) classes.push('month-day--has-tasks')

              return (
                <div key={day.getDate()} className="month-cell">
                  <button
                    className={classes.join(' ')}
                    onClick={() => setSelectedDay(day)}
                    aria-label={t('calendar.dayLabel', { ...dateParts(day), tasks: dayTasks.length })}
                  >
                    {day.getDate()}
                  </button>
                  {/* Quick preview, shown by CSS on hover; the side panel has the same data */}
                  {!selectedDay && dayTasks.length > 0 && (
                    <div className="month-preview" aria-hidden="true">
                      <div className="month-panel-title">{t('calendar.dailyTasks')}</div>
                      <ol>
                        {dayTasks.map((task) => (
                          <li key={task.id}>{task.title}</li>
                        ))}
                      </ol>
                    </div>
                  )}
                </div>
              )
            })}
          </div>

          <button className="month-today" onClick={() => showMonth(new Date())}>
            {t('calendar.buttons.today')}
          </button>
        </div>

        {selectedDay && (
          <div className="month-panel">
            <div className="month-panel-title">{t('calendar.tasksFor', dateParts(selectedDay))}</div>
            {selectedDayTasks.length > 0 ? (
              <ol className="month-panel-list">
                {selectedDayTasks.map((task) => (
                  <li key={task.id}>
                    <button className="month-task" onClick={() => setSelectedTask(task)}>
                      {task.isUrgent && (
                        <span role="img" aria-label={t('states.urgent')}>
                          ⚠️{' '}
                        </span>
                      )}
                      {task.title}
                    </button>
                  </li>
                ))}
              </ol>
            ) : (
              !isLoading && !hasError && <div>{t('calendar.noTasks')}</div>
            )}
            <button className="month-panel-close" onClick={() => setSelectedDay(null)}>
              {t('calendar.buttons.close')}
            </button>
          </div>
        )}
      </div>

      {selectedTask && <TaskModal task={selectedTask} onClose={closeModal} />}
    </div>
  )
}

export default Month
