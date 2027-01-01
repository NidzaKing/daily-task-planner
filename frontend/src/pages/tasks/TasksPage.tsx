import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { FiX } from 'react-icons/fi'
import { Link } from 'react-router-dom'
import { deactivateTask, getAllTasks, searchTasks } from '../../api/tasks'
import type { Task } from '../../api/types'
import DateFormatter from '../../components/DateFormatter/DateFormatter'
import Header from '../../components/Header/Header'
import SharePopup from './SharePopup'
import './TasksPage.css'

type ErrorKey = 'load' | 'delete'

const TasksPage = () => {
  const { t } = useTranslation('tasks')

  const [tasks, setTasks] = useState<Task[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [errorKey, setErrorKey] = useState<ErrorKey | null>(null)
  const [searchTerm, setSearchTerm] = useState('')
  const [selectedIds, setSelectedIds] = useState<Set<number>>(new Set())
  const [showShare, setShowShare] = useState(false)

  async function loadTasks(text?: string) {
    try {
      const data = text ? await searchTasks({ text }) : await getAllTasks()
      setTasks(data.filter((task) => task.isActive))
      setErrorKey(null)
    } catch {
      setErrorKey('load')
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    let cancelled = false

    getAllTasks()
      .then((data) => {
        if (!cancelled) {
          setTasks(data.filter((task) => task.isActive))
        }
      })
      .catch(() => {
        if (!cancelled) {
          setErrorKey('load')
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

  async function runSearch(text: string) {
    setIsLoading(true)
    setSelectedIds(new Set())
    await loadTasks(text.trim() || undefined)
  }

  function handleClearSearch() {
    setSearchTerm('')
    void runSearch('')
  }

  function toggleSelected(taskId: number, checked: boolean) {
    setSelectedIds((previous) => {
      const next = new Set(previous)
      if (checked) {
        next.add(taskId)
      } else {
        next.delete(taskId)
      }
      return next
    })
  }

  async function handleDelete() {
    if (selectedIds.size === 0 || !window.confirm(t('confirmDelete'))) {
      return
    }

    let failed = false
    try {
      await Promise.all([...selectedIds].map((id) => deactivateTask(id)))
    } catch {
      failed = true
    }

    setSelectedIds(new Set())
    await loadTasks(searchTerm.trim() || undefined)
    if (failed) {
      setErrorKey('delete')
    }
  }

  const selectedTasks = tasks.filter((task) => selectedIds.has(task.id))

  return (
    <div className="main-container">
      <Header />

      <div className="controls">
        <Link to="/add-task" style={{ textDecoration: 'none' }}>
          <button className="new-task-btn">{t('controls.newTask')}</button>
        </Link>

        <div className="search-bar">
          <button className="menu-icon" onClick={handleClearSearch} title={t('controls.clearSearch')}>
            <FiX />
          </button>
          <input
            type="text"
            placeholder={t('controls.searchPlaceholder')}
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === 'Enter') {
                void runSearch(searchTerm)
              }
            }}
          />
          <button
            className="search-icon"
            onClick={() => void runSearch(searchTerm)}
            title={t('controls.search')}
          >
            🔍
          </button>
        </div>

        <div className="action-icons">
          <button
            className="share"
            onClick={() => setShowShare(true)}
            title={t('controls.actions.share')}
          >
            🔗
          </button>
          <button
            className="delete"
            onClick={() => void handleDelete()}
            title={t('controls.actions.delete')}
          >
            🗑️
          </button>
        </div>
      </div>

      {errorKey && <div className="content-error">{t(`errors.${errorKey}`)}</div>}

      {showShare && (
        <SharePopup
          selectedTasks={selectedTasks}
          onClose={() => setShowShare(false)}
          onShared={() => setSelectedIds(new Set())}
        />
      )}

      <div className="table-container">
        {isLoading ? (
          <div className="content-loading">{t('states.loading')}</div>
        ) : tasks.length === 0 ? (
          <div className="content-loading">{t('states.empty')}</div>
        ) : (
          <table className="task-table">
            <thead>
              <tr className="column-labels">
                <th></th>
                <th>{t('columns.title')}</th>
                <th>{t('columns.startDate')}</th>
                <th>{t('columns.endDate')}</th>
                <th>{t('columns.description')}</th>
                <th>{t('columns.urgent')}</th>
              </tr>
            </thead>
            <tbody>
              {tasks.map((task) => (
                <tr key={task.id} className="task-row">
                  <td>
                    <input
                      type="checkbox"
                      aria-label={task.title}
                      checked={selectedIds.has(task.id)}
                      onChange={(e) => toggleSelected(task.id, e.target.checked)}
                    />
                  </td>
                  <td className="task-cell">{task.title}</td>
                  <td>
                    <div className="task-date">
                      <DateFormatter value={task.startDate} />
                    </div>
                  </td>
                  <td>
                    <div className="task-date">
                      <DateFormatter value={task.endDate} />
                    </div>
                  </td>
                  <td className="task-cell">{task.description}</td>
                  <td className="task-cell task-cell--is-urgent">
                    {task.isUrgent && (
                      <span className="urgent-indicator" title={t('states.urgent')}>
                        ⚠️
                      </span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* AI chat dodajemo u koraku 6e */}
    </div>
  )
}

export default TasksPage