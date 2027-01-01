import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { ApiError } from '../../api/client'
import { getSharedTasks, shareTasks } from '../../api/tasks'
import type { SharedTask, Task, User } from '../../api/types'
import { getAllUsers } from '../../api/users'
import { useAuth } from '../../auth/useAuth'
import DateFormatter from '../../components/DateFormatter/DateFormatter'

type Mode = 'view' | 'share'

interface SharePopupProps {
  selectedTasks: Task[]
  onClose: () => void
  onShared: () => void
}

const SharePopup = ({ selectedTasks, onClose, onShared }: SharePopupProps) => {
  const { t } = useTranslation('tasks')
  const { session } = useAuth()
  const currentUserId = session?.userId

  const [mode, setMode] = useState<Mode>('view')
  const [users, setUsers] = useState<User[]>([])
  const [sharedTasks, setSharedTasks] = useState<SharedTask[]>([])
  const [friendId, setFriendId] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSharing, setIsSharing] = useState(false)
  const [errorKey, setErrorKey] = useState<string | null>(null)
  const [success, setSuccess] = useState(false)

  useEffect(() => {
    let cancelled = false

    Promise.all([getSharedTasks(), getAllUsers()])
      .then(([shared, allUsers]) => {
        if (!cancelled) {
          setSharedTasks(shared)
          setUsers(allUsers)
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

  const friends = users.filter((user) => user.id !== currentUserId)

  const nameOf = (id: number): string => {
    if (id === currentUserId) {
      return t('share.you')
    }
    const user = users.find((candidate) => candidate.id === id)
    if (!user) {
      return '—'
    }
    return [user.name, user.lastName].filter(Boolean).join(' ') || user.username
  }

  async function handleShare() {
    if (!friendId || selectedTasks.length === 0) {
      return
    }

    setIsSharing(true)
    setErrorKey(null)
    setSuccess(false)

    try {
      await shareTasks({
        friendId: Number(friendId),
        taskIds: selectedTasks.map((task) => task.id),
      })
      setSuccess(true)
      setFriendId('')
      onShared()

      const refreshed = await getSharedTasks().catch(() => null)
      if (refreshed) {
        setSharedTasks(refreshed)
      }
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) {
        setErrorKey('alreadyShared')
      } else if (err instanceof ApiError && err.status === 404) {
        setErrorKey('notFound')
      } else {
        setErrorKey('generic')
      }
    } finally {
      setIsSharing(false)
    }
  }

  return (
    <div className="popup-overlay">
      <div className="share-popup">
        <div className="popup-header">
          <h2>{t(`share.title.${mode}`)}</h2>
          <button className="close-popup" onClick={onClose}>
            &times;
          </button>
        </div>

        <div className="share-mode-toggle">
          {(['view', 'share'] as const).map((tab) => (
            <button
              key={tab}
              className={`mode-btn ${mode === tab ? 'active' : ''}`}
              onClick={() => setMode(tab)}
            >
              {t(`share.tabs.${tab}`)}
            </button>
          ))}
        </div>

        {errorKey && <div className="popup-error">{t(`share.errors.${errorKey}`)}</div>}
        {success && <div className="popup-success">{t('share.success')}</div>}

        {isLoading ? (
          <div className="popup-loading">{t('share.loading')}</div>
        ) : mode === 'view' ? (
          <div className="shared-tasks-content">
            {sharedTasks.length > 0 ? (
              <table className="shared-task-table">
                <thead>
                  <tr>
                    <th>{t('share.columns.title')}</th>
                    <th>{t('share.columns.sharedBy')}</th>
                    <th>{t('share.columns.sharedWith')}</th>
                    <th>{t('share.columns.startDate')}</th>
                    <th>{t('share.columns.endDate')}</th>
                  </tr>
                </thead>
                <tbody>
                  {sharedTasks.map((task) => (
                    <tr key={`${task.id}-${task.friendId}`}>
                      <td>{task.title}</td>
                      <td>{nameOf(task.userId)}</td>
                      <td>{nameOf(task.friendId)}</td>
                      <td>
                        <DateFormatter value={task.startDate} />
                      </td>
                      <td>
                        <DateFormatter value={task.endDate} />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            ) : (
              <p>{t('share.noShared')}</p>
            )}
          </div>
        ) : (
          <div className="share-tasks-form">
            <div className="form-group">
              <label>{t('share.selectFriend')}</label>
              <select value={friendId} onChange={(e) => setFriendId(e.target.value)}>
                <option value="">{t('share.selectUser')}</option>
                {friends.map((user) => (
                  <option key={user.id} value={user.id}>
                    {[user.name, user.lastName].filter(Boolean).join(' ') || user.username}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label>{t('share.selectedTasks')}</label>
              {selectedTasks.length > 0 ? (
                <ul className="selected-tasks-list">
                  {selectedTasks.map((task) => (
                    <li key={task.id}>{task.title}</li>
                  ))}
                </ul>
              ) : (
                <p>{t('share.noneSelected')}</p>
              )}
            </div>

            <button
              className="share-submit-btn"
              onClick={() => void handleShare()}
              disabled={!friendId || selectedTasks.length === 0 || isSharing}
            >
              {t('share.submit')}
            </button>
          </div>
        )}

        <div className="popup-footer">
          <button onClick={onClose} className="popup-close-btn">
            {t('share.close')}
          </button>
        </div>
      </div>
    </div>
  )
}

export default SharePopup