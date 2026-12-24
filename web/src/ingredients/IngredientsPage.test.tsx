import { cleanup, fireEvent, screen, within } from '@testing-library/react'
import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import { renderWithProviders } from '../test/render.tsx'
import { IngredientsPage } from './IngredientsPage.tsx'

const msal = vi.hoisted(() => ({
  instance: {
    acquireTokenSilent: vi.fn(),
    acquireTokenRedirect: vi.fn(),
  },
  accounts: [{ homeAccountId: 'ada' }],
}))

vi.mock('@azure/msal-react', () => ({
  useIsAuthenticated: () => true,
  useMsal: () => ({ instance: msal.instance, accounts: msal.accounts }),
}))

const endpoint = 'https://api.example.test/api/v1/ingredients'
const egg = {
  id: 'egg-id',
  name: 'Egg',
  baseUnit: 'g',
  kcal: 143,
  protein: 12.6,
  carbs: 0.7,
  fat: 9.5,
  unitsPerPiece: 50,
  archivedAt: null,
}
const milk = {
  id: 'milk-id',
  name: 'Milk',
  baseUnit: 'ml',
  kcal: 64,
  protein: 3.3,
  carbs: 4.8,
  fat: 3.6,
  unitsPerPiece: null,
  archivedAt: null,
}

let fetch: ReturnType<typeof vi.fn>

function json(body: unknown, status = 200) {
  return new Response(JSON.stringify(body), { status })
}

function writeHeaders() {
  return { 'Content-Type': 'application/json', Authorization: 'Bearer token' }
}

function fill(label: string, value: string) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } })
}

function fillEgg() {
  fill('Name', 'Egg')
  fill('Base unit', 'g')
  fill('Kcal per 100', '143')
  fill('Protein per 100', '12.6')
  fill('Carbs per 100', '0.7')
  fill('Fat per 100', '9.5')
  fill('Piece size', '50')
}

beforeEach(() => {
  vi.stubEnv('VITE_API_BASE_URL', 'https://api.example.test')
  vi.stubEnv('VITE_AUTH_CLIENT_ID', 'web-client-id')
  vi.stubEnv('VITE_AUTH_AUTHORITY', 'https://tenant.ciamlogin.com/tenant-id')
  vi.stubEnv('VITE_API_SCOPE', 'api://api-client-id/access_as_user')
  msal.instance.acquireTokenSilent.mockResolvedValue({ accessToken: 'token' })
  fetch = vi.fn()
  vi.stubGlobal('fetch', fetch)
})

afterEach(() => {
  cleanup()
  vi.clearAllMocks()
  vi.unstubAllEnvs()
  vi.unstubAllGlobals()
})

it('lists the ingredients from the API', async () => {
  fetch.mockResolvedValue(json([egg, milk]))

  renderWithProviders(<IngredientsPage />)

  expect(await screen.findByRole('cell', { name: 'Egg' })).toBeDefined()
  expect(screen.getByRole('cell', { name: 'Milk' })).toBeDefined()
  expect(fetch).toHaveBeenCalledWith(endpoint, { headers: { Authorization: 'Bearer token' } })
})

it('searches ingredients by name', async () => {
  fetch.mockResolvedValue(json([egg]))
  renderWithProviders(<IngredientsPage />)
  await screen.findByRole('cell', { name: 'Egg' })

  fireEvent.change(screen.getByRole('searchbox', { name: 'Search ingredients' }), {
    target: { value: 'egg plant' },
  })

  await vi.waitFor(() =>
    expect(fetch).toHaveBeenCalledWith(`${endpoint}?search=egg%20plant`, {
      headers: { Authorization: 'Bearer token' },
    }),
  )
})

it('adds an ingredient', async () => {
  fetch
    .mockResolvedValueOnce(json([]))
    .mockResolvedValueOnce(json({ id: 'egg-id' }, 201))
    .mockResolvedValue(json([egg]))
  renderWithProviders(<IngredientsPage />)

  fireEvent.click(await screen.findByRole('button', { name: 'Add ingredient' }))
  fillEgg()
  fireEvent.click(screen.getByRole('button', { name: 'Save' }))

  expect(await screen.findByRole('cell', { name: 'Egg' })).toBeDefined()
  expect(fetch).toHaveBeenCalledWith(endpoint, {
    method: 'POST',
    headers: writeHeaders(),
    body: JSON.stringify({
      name: 'Egg',
      baseUnit: 'g',
      kcal: 143,
      protein: 12.6,
      carbs: 0.7,
      fat: 9.5,
      unitsPerPiece: 50,
    }),
  })
  expect(screen.queryByRole('button', { name: 'Save' })).toBeNull()
})

it('sends no piece size when it is left empty', async () => {
  fetch
    .mockResolvedValueOnce(json([]))
    .mockResolvedValueOnce(json({ id: 'egg-id' }, 201))
    .mockResolvedValue(json([egg]))
  renderWithProviders(<IngredientsPage />)

  fireEvent.click(await screen.findByRole('button', { name: 'Add ingredient' }))
  fillEgg()
  fill('Piece size', '')
  fireEvent.click(screen.getByRole('button', { name: 'Save' }))

  await vi.waitFor(() =>
    expect(fetch).toHaveBeenCalledWith(endpoint, expect.objectContaining({ method: 'POST' })),
  )
  const body = JSON.parse(fetch.mock.calls[1][1].body as string)
  expect(body.unitsPerPiece).toBeNull()
})

it('shows the error from the API when the name is taken', async () => {
  fetch
    .mockResolvedValueOnce(json([egg]))
    .mockResolvedValueOnce(json({ status: 409, detail: "An ingredient named 'egg' already exists." }, 409))
  renderWithProviders(<IngredientsPage />)

  fireEvent.click(await screen.findByRole('button', { name: 'Add ingredient' }))
  fillEgg()
  fill('Name', 'egg')
  fireEvent.click(screen.getByRole('button', { name: 'Save' }))

  expect((await screen.findByRole('alert')).textContent).toBe("An ingredient named 'egg' already exists.")
  expect(screen.getByRole('button', { name: 'Save' })).toBeDefined()
})

it.each([
  ['Kcal per 100', '-1', 'Kcal per 100 must be 0 or more.'],
  ['Fat per 100', '', 'Fat per 100 must be 0 or more.'],
  ['Piece size', '0', 'Piece size must be more than 0.'],
  ['Name', '  ', 'Name is required.'],
])('does not send %s = "%s"', async (label, value, message) => {
  fetch.mockResolvedValue(json([]))
  renderWithProviders(<IngredientsPage />)

  fireEvent.click(await screen.findByRole('button', { name: 'Add ingredient' }))
  fillEgg()
  fill(label, value)
  fireEvent.click(screen.getByRole('button', { name: 'Save' }))

  expect((await screen.findByRole('alert')).textContent).toBe(message)
  expect(fetch).toHaveBeenCalledTimes(1)
})

it('edits an ingredient', async () => {
  fetch
    .mockResolvedValueOnce(json([egg]))
    .mockResolvedValueOnce(new Response(null, { status: 204 }))
    .mockResolvedValue(json([{ ...egg, name: 'Duck egg' }]))
  renderWithProviders(<IngredientsPage />)

  fireEvent.click(await screen.findByRole('button', { name: 'Edit Egg' }))
  expect((screen.getByLabelText('Kcal per 100') as HTMLInputElement).value).toBe('143')
  fill('Name', 'Duck egg')
  fireEvent.click(screen.getByRole('button', { name: 'Save' }))

  expect(await screen.findByRole('cell', { name: 'Duck egg' })).toBeDefined()
  expect(fetch).toHaveBeenCalledWith(`${endpoint}/egg-id`, {
    method: 'PUT',
    headers: writeHeaders(),
    body: JSON.stringify({
      name: 'Duck egg',
      baseUnit: 'g',
      kcal: 143,
      protein: 12.6,
      carbs: 0.7,
      fat: 9.5,
      unitsPerPiece: 50,
    }),
  })
})

it('archives an ingredient', async () => {
  fetch
    .mockResolvedValueOnce(json([egg, milk]))
    .mockResolvedValueOnce(new Response(null, { status: 204 }))
    .mockResolvedValue(json([milk]))
  renderWithProviders(<IngredientsPage />)

  const row = (await screen.findByRole('cell', { name: 'Egg' })).closest('tr')!
  fireEvent.click(within(row).getByRole('button', { name: 'Archive Egg' }))

  await vi.waitFor(() => expect(screen.queryByRole('cell', { name: 'Egg' })).toBeNull())
  expect(fetch).toHaveBeenCalledWith(`${endpoint}/egg-id`, {
    method: 'DELETE',
    headers: { Authorization: 'Bearer token' },
  })
})
