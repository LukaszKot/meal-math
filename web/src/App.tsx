import { useIsAuthenticated, useMsal } from '@azure/msal-react'
import { useQuery } from '@tanstack/react-query'
import { NavLink, Route, Routes } from 'react-router'
import { useApi } from './api.ts'
import { authConfig } from './config.ts'
import { IngredientsPage } from './ingredients/IngredientsPage.tsx'

interface Me {
  id: string
  name: string | null
  email: string | null
}

function App() {
  const { instance } = useMsal()
  const isAuthenticated = useIsAuthenticated()

  return (
    <main>
      <h1>Meal Math</h1>
      {isAuthenticated ? (
        <>
          <nav>
            <NavLink to="/">Home</NavLink> <NavLink to="/ingredients">Ingredients</NavLink>
          </nav>
          <SignedInUser />
          <button onClick={() => instance.logoutRedirect()}>Sign out</button>
          <Routes>
            <Route path="/" element={null} />
            <Route path="/ingredients" element={<IngredientsPage />} />
          </Routes>
        </>
      ) : (
        <button onClick={() => instance.loginRedirect({ scopes: [authConfig().apiScope] })}>
          Sign in
        </button>
      )}
    </main>
  )
}

function SignedInUser() {
  const api = useApi()
  const { data: me } = useQuery({ queryKey: ['me'], queryFn: () => api<Me>('/api/v1/me') })
  return me ? <p>Signed in as {me.name ?? me.email}</p> : null
}

export default App
