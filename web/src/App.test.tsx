import { InteractionRequiredAuthError } from '@azure/msal-browser'
import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import App from './App.tsx'
import { renderWithProviders } from './test/render.tsx'

const msal = vi.hoisted(() => ({
  isAuthenticated: false,
  instance: {
    loginRedirect: vi.fn(),
    logoutRedirect: vi.fn(),
    acquireTokenSilent: vi.fn(),
    acquireTokenRedirect: vi.fn(),
  },
  accounts: [{ homeAccountId: 'ada' }],
}))

vi.mock('@azure/msal-react', () => ({
  useIsAuthenticated: () => msal.isAuthenticated,
  useMsal: () => ({ instance: msal.instance, accounts: msal.accounts }),
}))

const scopes = ['api://api-client-id/access_as_user']

beforeEach(() => {
  vi.stubEnv('VITE_API_BASE_URL', 'https://api.example.test')
  vi.stubEnv('VITE_AUTH_CLIENT_ID', 'web-client-id')
  vi.stubEnv('VITE_AUTH_AUTHORITY', 'https://tenant.ciamlogin.com/tenant-id')
  vi.stubEnv('VITE_API_SCOPE', scopes[0])
})

afterEach(() => {
  cleanup()
  msal.isAuthenticated = false
  vi.clearAllMocks()
  vi.unstubAllEnvs()
  vi.unstubAllGlobals()
})

it('renders the app title', () => {
  renderWithProviders(<App />)

  expect(screen.getByRole('heading', { name: 'Meal Math' })).toBeDefined()
})

it('signs in with the API scope', () => {
  renderWithProviders(<App />)

  fireEvent.click(screen.getByRole('button', { name: 'Sign in' }))

  expect(msal.instance.loginRedirect).toHaveBeenCalledWith({ scopes })
})

it('shows the signed-in user from the API', async () => {
  msal.isAuthenticated = true
  msal.instance.acquireTokenSilent.mockResolvedValue({ accessToken: 'token' })
  const fetch = vi.fn().mockResolvedValue(
    new Response(JSON.stringify({ id: 'ada-id', name: 'Ada Lovelace', email: 'ada@example.test' })),
  )
  vi.stubGlobal('fetch', fetch)

  renderWithProviders(<App />)

  expect(await screen.findByText('Signed in as Ada Lovelace')).toBeDefined()
  expect(msal.instance.acquireTokenSilent).toHaveBeenCalledWith({
    scopes,
    account: msal.accounts[0],
  })
  expect(fetch).toHaveBeenCalledWith('https://api.example.test/api/v1/me', {
    headers: { Authorization: 'Bearer token' },
  })
})

it('falls back to a redirect when a token cannot be acquired silently', async () => {
  msal.isAuthenticated = true
  msal.instance.acquireTokenSilent.mockRejectedValue(
    new InteractionRequiredAuthError('interaction_required', 'Sign in again.'),
  )
  vi.stubGlobal('fetch', vi.fn())

  renderWithProviders(<App />)

  await vi.waitFor(() =>
    expect(msal.instance.acquireTokenRedirect).toHaveBeenCalledWith({
      scopes,
      account: msal.accounts[0],
    }),
  )
  expect(fetch).not.toHaveBeenCalled()
})

it('does not redirect when acquiring a token fails for another reason', async () => {
  msal.isAuthenticated = true
  msal.instance.acquireTokenSilent.mockRejectedValue(new Error('invalid_scope'))
  vi.stubGlobal('fetch', vi.fn())

  renderWithProviders(<App />)

  await vi.waitFor(() => expect(msal.instance.acquireTokenSilent).toHaveBeenCalled())
  await Promise.resolve()
  expect(msal.instance.acquireTokenRedirect).not.toHaveBeenCalled()
  expect(fetch).not.toHaveBeenCalled()
})

it('signs out', () => {
  msal.isAuthenticated = true
  msal.instance.acquireTokenSilent.mockReturnValue(new Promise(() => {}))

  renderWithProviders(<App />)

  fireEvent.click(screen.getByRole('button', { name: 'Sign out' }))

  expect(msal.instance.logoutRedirect).toHaveBeenCalled()
})

it('opens the ingredients page from the navigation', async () => {
  msal.isAuthenticated = true
  msal.instance.acquireTokenSilent.mockResolvedValue({ accessToken: 'token' })
  vi.stubGlobal(
    'fetch',
    vi.fn((url: string) =>
      Promise.resolve(
        new Response(JSON.stringify(url.endsWith('/me') ? { id: 'ada-id', name: 'Ada' } : [])),
      ),
    ),
  )

  renderWithProviders(<App />)

  fireEvent.click(screen.getByRole('link', { name: 'Ingredients' }))

  expect(await screen.findByRole('heading', { name: 'Ingredients' })).toBeDefined()
})
