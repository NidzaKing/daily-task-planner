import { useEffect } from 'react'
import { useTranslation } from 'react-i18next'
import type { Task } from '../../api/types'
import DateFormatter from '../DateFormatter/DateFormatter'
import './TaskModal.css'

interface TaskModalProps {
  task: Task
  onClose: () => void
}

/** Read-only task details, opened from the calendar views. */
const TaskModal = ({ task, onClose }: TaskModalProps) => {
  const { t } = useTranslation('taskModal')

  useEffect(() => {
    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        onClose()
      }
    }

    window.addEventListener('keydown', handleKeyDown)
    return () => window.removeEventListener('keydown', handleKeyDown)
  }, [onClose])

  return (
    <div className="task-modal-overlay" onClick={onClose}>
      <div
        className="task-modal"
        role="dialog"
        aria-modal="true"
        aria-label={task.title}
        onClick={(e) => e.stopPropagation()}
      >
        <h2>{task.title}</h2>
        <p>
          <b>{t('description')}:</b> {task.description || '—'}
        </p>
        <p>
          <b>{t('startDate')}:</b> <DateFormatter value={task.startDate} />
        </p>
        <p>
          <b>{t('endDate')}:</b> <DateFormatter value={task.endDate} />
        </p>
        <p>
          <b>{t('urgent')}:</b> {t(task.isUrgent ? 'yes' : 'no')}
        </p>
        <button className="task-modal-close" onClick={onClose} autoFocus>
          {t('close')}
        </button>
      </div>
    </div>
  )
}

export default TaskModal
