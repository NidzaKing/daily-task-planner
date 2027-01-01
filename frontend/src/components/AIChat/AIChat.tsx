import { useEffect, useRef, useState, type KeyboardEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { askAssistant, clearChatHistory, getChatHistory } from '../../api/ai'
import { ApiError } from '../../api/client'
import './AIChat.css'

interface Message {
  text: string
  isUser: boolean
}

const AIChat = () => {
  const { t } = useTranslation('aiChat')

  const [isOpen, setIsOpen] = useState(false)
  const [hasLoadedHistory, setHasLoadedHistory] = useState(false)
  const [message, setMessage] = useState('')
  const [endDate, setEndDate] = useState('')
  const [isLoading, setIsLoading] = useState(false)
  const [messages, setMessages] = useState<Message[]>([])
  const messagesEndRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' })
  }, [messages, isLoading, isOpen])

  async function togglePopup() {
    const opening = !isOpen
    setIsOpen(opening)

    if (opening && !hasLoadedHistory) {
      setHasLoadedHistory(true)
      try {
        const history = await getChatHistory()
        setMessages((current) => [
          ...history.map((item) => ({ text: item.content, isUser: item.role === 'user' })),
          ...current,
        ])
      } catch {
        // Prazan razgovor je prihvatljiv ako istorija nije dostupna.
      }
    }
  }

  function handleKeyDown(e: KeyboardEvent<HTMLTextAreaElement>) {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault()
      void handleSend()
    }
  }

  async function handleSend() {
    const query = message.trim()
    if (!query || isLoading) {
      return
    }

    setIsLoading(true)
    setMessages((current) => [...current, { text: query, isUser: true }])
    setMessage('')

    try {
      const answer = await askAssistant(query, endDate || undefined)
      setMessages((current) => [...current, { text: answer, isUser: false }])
    } catch (err) {
      const text =
        err instanceof ApiError && err.status === 503 ? t('errors.unavailable') : t('errors.generic')
      setMessages((current) => [...current, { text, isUser: false }])
    } finally {
      setIsLoading(false)
    }
  }

  async function handleClear() {
    try {
      await clearChatHistory()
      setMessages([])
    } catch {
      // Razgovor ostaje prikazan ako brisanje nije uspelo.
    }
  }

  return (
    <>
      <button className="ai-button" onClick={() => void togglePopup()}>
        <span className="ai-emoji">🤖</span>
      </button>

      {isOpen && (
        <div className="ai-popup">
          <div className="ai-popup-header">
            <h3>{t('title')}</h3>
            {messages.length > 0 && (
              <button
                className="ai-clear-button"
                onClick={() => void handleClear()}
                disabled={isLoading}
              >
                {t('clear')}
              </button>
            )}
          </div>

          {messages.length > 0 && (
            <div className="ai-messages">
              {messages.map((msg, index) => (
                <div
                  key={index}
                  className={`ai-chat ${msg.isUser ? 'user-message' : 'ai-message'}`}
                  style={{ whiteSpace: 'pre-wrap' }}
                >
                  {msg.text}
                </div>
              ))}
              {isLoading && (
                <div className="ai-message ai-message-loading">{t('thinking')}</div>
              )}
              <div ref={messagesEndRef} />
            </div>
          )}

          <textarea
            placeholder={t('placeholder')}
            rows={3}
            className="ai-textarea"
            value={message}
            onChange={(e) => setMessage(e.target.value)}
            onKeyDown={handleKeyDown}
            disabled={isLoading}
          />

          <div className="ai-input-footer">
            <span>{t('datePrompt')}</span>
            <div className="ai-date-picker-container">
              <input
                type="date"
                className="ai-date-picker"
                value={endDate}
                onChange={(e) => setEndDate(e.target.value)}
                disabled={isLoading}
              />
            </div>
            <button
              className="ai-send-button"
              onClick={() => void handleSend()}
              disabled={isLoading || !message.trim()}
            >
              {isLoading ? t('sending') : t('send')}
            </button>
          </div>
        </div>
      )}
    </>
  )
}

export default AIChat