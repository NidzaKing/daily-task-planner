import { request } from './client'
import type { ChatHistoryMessage } from './types'

export const askAssistant = (query: string, date?: string): Promise<string> =>
  request('/Ai/query-llm', {
    method: 'POST',
    body: { query, date: date || undefined },
    parseAs: 'text',
  })

export const getChatHistory = (): Promise<ChatHistoryMessage[]> => request('/Ai/history')

export const clearChatHistory = (): Promise<{ message: string }> =>
  request('/Ai/clear-chat-history', { method: 'POST' })