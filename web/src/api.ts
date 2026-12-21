import { InteractionRequiredAuthError } from '@azure/msal-browser'
import { useMsal } from '@azure/msal-react'
import { useCallback } from 'react'
import { apiBaseUrl, authConfig } from './config.ts'

export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

interface Problem {
  title?: string
  detail?: string
}

export function useApi() {
  const { instance, accounts } = useMsal()
  const account = accounts[0]

  return useCallback(
    async <T = void>(path: string, init?: RequestInit): Promise<T> => {
      const request = { scopes: [authConfig().apiScope], account }
      let token
      try {
        token = await instance.acquireTokenSilent(request)
      } catch (error) {
        if (error instanceof InteractionRequiredAuthError) {
          await instance.acquireTokenRedirect(request)
        }
        throw error
      }
      const response = await fetch(`${apiBaseUrl()}${path}`, {
        ...init,
        headers: { ...init?.headers, Authorization: `Bearer ${token.accessToken}` },
      })
      if (!response.ok) {
        const problem = (await response.json().catch(() => ({}))) as Problem
        throw new ApiError(
          response.status,
          problem.detail ?? problem.title ?? `The request failed with ${response.status}.`,
        )
      }
      return (response.status === 204 ? undefined : await response.json()) as T
    },
    [instance, account],
  )
}
