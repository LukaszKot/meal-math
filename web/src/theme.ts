import { createTheme } from '@mui/material/styles'

export const theme = createTheme({
  cssVariables: true,
  colorSchemes: {
    light: { palette: { primary: { main: '#2e7d32' } } },
    dark: { palette: { primary: { main: '#81c784' } } },
  },
  typography: { fontFamily: "system-ui, 'Segoe UI', Roboto, sans-serif" },
})
