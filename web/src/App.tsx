import { useIsAuthenticated, useMsal } from '@azure/msal-react'
import AppBar from '@mui/material/AppBar'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Container from '@mui/material/Container'
import Toolbar from '@mui/material/Toolbar'
import Typography from '@mui/material/Typography'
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
    <>
      <AppBar position="static">
        <Toolbar sx={{ flexWrap: 'wrap', gap: 1 }}>
          <Typography variant="h6" component="h1" sx={{ mr: 2 }}>
            Meal Math
          </Typography>
          {isAuthenticated ? (
            <>
              <Box component="nav" sx={{ flexGrow: 1, '& .active': { textDecoration: 'underline' } }}>
                <Button color="inherit" component={NavLink} to="/">
                  Home
                </Button>
                <Button color="inherit" component={NavLink} to="/ingredients">
                  Ingredients
                </Button>
              </Box>
              <SignedInUser />
              <Button color="inherit" onClick={() => instance.logoutRedirect()}>
                Sign out
              </Button>
            </>
          ) : (
            <Button
              color="inherit"
              sx={{ ml: 'auto' }}
              onClick={() => instance.loginRedirect({ scopes: [authConfig().apiScope] })}
            >
              Sign in
            </Button>
          )}
        </Toolbar>
      </AppBar>
      {isAuthenticated && (
        <Container component="main" sx={{ py: 3 }}>
          <Routes>
            <Route path="/" element={null} />
            <Route path="/ingredients" element={<IngredientsPage />} />
          </Routes>
        </Container>
      )}
    </>
  )
}

function SignedInUser() {
  const api = useApi()
  const { data: me } = useQuery({ queryKey: ['me'], queryFn: () => api<Me>('/api/v1/me') })
  return me ? <Typography variant="body2">Signed in as {me.name ?? me.email}</Typography> : null
}

export default App
