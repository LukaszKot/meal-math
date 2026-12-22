import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import Paper from '@mui/material/Paper'
import Stack from '@mui/material/Stack'
import Table from '@mui/material/Table'
import TableBody from '@mui/material/TableBody'
import TableCell from '@mui/material/TableCell'
import TableContainer from '@mui/material/TableContainer'
import TableHead from '@mui/material/TableHead'
import TableRow from '@mui/material/TableRow'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { type Ingredient, useArchiveIngredient, useIngredients } from './api.ts'
import { IngredientForm } from './IngredientForm.tsx'

export function IngredientsPage() {
  const [search, setSearch] = useState('')
  const [editing, setEditing] = useState<Ingredient | 'new'>()
  const ingredients = useIngredients(search.trim())
  const archive = useArchiveIngredient()

  return (
    <Stack component="section" spacing={2}>
      <Typography variant="h4" component="h2">
        Ingredients
      </Typography>
      <Stack direction="row" spacing={2} sx={{ justifyContent: 'space-between' }}>
        <TextField
          type="search"
          size="small"
          placeholder="Search"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          slotProps={{ htmlInput: { 'aria-label': 'Search ingredients' } }}
        />
        <Button
          variant="contained"
          sx={{ flexShrink: 0 }}
          onClick={() => setEditing('new')}
        >
          Add ingredient
        </Button>
      </Stack>
      {editing && (
        <IngredientForm
          key={editing === 'new' ? 'new' : editing.id}
          ingredient={editing === 'new' ? undefined : editing}
          onDone={() => setEditing(undefined)}
        />
      )}
      {ingredients.error && <Alert severity="error">{ingredients.error.message}</Alert>}
      {archive.error && <Alert severity="error">{archive.error.message}</Alert>}
      <TableContainer component={Paper} variant="outlined">
        <Table size="small" sx={{ '& td, & th': { whiteSpace: 'nowrap' } }}>
          <TableHead>
            <TableRow>
              <TableCell>Name</TableCell>
              <TableCell>Per 100</TableCell>
              <TableCell align="right">Kcal</TableCell>
              <TableCell align="right">Protein</TableCell>
              <TableCell align="right">Carbs</TableCell>
              <TableCell align="right">Fat</TableCell>
              <TableCell align="right">Piece</TableCell>
              <TableCell />
            </TableRow>
          </TableHead>
          <TableBody>
            {ingredients.data?.map((ingredient) => (
              <TableRow key={ingredient.id} hover>
                <TableCell>{ingredient.name}</TableCell>
                <TableCell>{ingredient.baseUnit}</TableCell>
                <TableCell align="right">{ingredient.kcal}</TableCell>
                <TableCell align="right">{ingredient.protein} g</TableCell>
                <TableCell align="right">{ingredient.carbs} g</TableCell>
                <TableCell align="right">{ingredient.fat} g</TableCell>
                <TableCell align="right">
                  {ingredient.unitsPerPiece === null
                    ? ''
                    : `${ingredient.unitsPerPiece} ${ingredient.baseUnit}`}
                </TableCell>
                <TableCell align="right">
                  <Button
                    size="small"
                    aria-label={`Edit ${ingredient.name}`}
                    onClick={() => setEditing(ingredient)}
                  >
                    Edit
                  </Button>
                  <Button
                    size="small"
                    color="error"
                    aria-label={`Archive ${ingredient.name}`}
                    onClick={() => archive.mutate(ingredient.id)}
                  >
                    Archive
                  </Button>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Stack>
  )
}
