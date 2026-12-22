import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Paper from '@mui/material/Paper'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { type FormEvent, useState } from 'react'
import { type BaseUnit, type Ingredient, type IngredientInput, useSaveIngredient } from './api.ts'

interface Fields {
  name: string
  baseUnit: BaseUnit
  kcal: string
  protein: string
  carbs: string
  fat: string
  unitsPerPiece: string
}

const nutritionFields = [
  ['kcal', 'Kcal per 100'],
  ['protein', 'Protein per 100'],
  ['carbs', 'Carbs per 100'],
  ['fat', 'Fat per 100'],
] as const

function fieldsOf(ingredient?: Ingredient): Fields {
  return {
    name: ingredient?.name ?? '',
    baseUnit: ingredient?.baseUnit ?? 'g',
    kcal: String(ingredient?.kcal ?? ''),
    protein: String(ingredient?.protein ?? ''),
    carbs: String(ingredient?.carbs ?? ''),
    fat: String(ingredient?.fat ?? ''),
    unitsPerPiece: String(ingredient?.unitsPerPiece ?? ''),
  }
}

function parse(fields: Fields): IngredientInput | string {
  const name = fields.name.trim()
  if (!name) {
    return 'Name is required.'
  }
  const nutrition = { kcal: 0, protein: 0, carbs: 0, fat: 0 }
  for (const [key, label] of nutritionFields) {
    const value = fields[key].trim() === '' ? NaN : Number(fields[key])
    if (!(value >= 0)) {
      return `${label} must be 0 or more.`
    }
    nutrition[key] = value
  }
  let unitsPerPiece = null
  if (fields.unitsPerPiece.trim() !== '') {
    unitsPerPiece = Number(fields.unitsPerPiece)
    if (!(unitsPerPiece > 0)) {
      return 'Piece size must be more than 0.'
    }
  }
  return { name, baseUnit: fields.baseUnit, ...nutrition, unitsPerPiece }
}

interface Props {
  ingredient?: Ingredient
  onDone: () => void
}

export function IngredientForm({ ingredient, onDone }: Props) {
  const save = useSaveIngredient()
  const [fields, setFields] = useState(() => fieldsOf(ingredient))
  const [invalid, setInvalid] = useState<string>()
  const error = invalid ?? save.error?.message

  const set = (key: keyof Fields) => (value: string) =>
    setFields((current) => ({ ...current, [key]: value }))

  const submit = (event: FormEvent) => {
    event.preventDefault()
    const input = parse(fields)
    if (typeof input === 'string') {
      setInvalid(input)
      return
    }
    setInvalid(undefined)
    save.mutate({ id: ingredient?.id, input }, { onSuccess: onDone })
  }

  return (
    <Paper component="form" variant="outlined" onSubmit={submit} noValidate sx={{ p: 2 }}>
      <Stack spacing={2}>
        <Typography variant="h6" component="h3">
          {ingredient ? `Edit ${ingredient.name}` : 'New ingredient'}
        </Typography>
        <Box
          sx={{
            display: 'grid',
            gap: 2,
            gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))',
          }}
        >
          <TextField
            label="Name"
            value={fields.name}
            onChange={(e) => set('name')(e.target.value)}
          />
          <TextField
            select
            label="Base unit"
            value={fields.baseUnit}
            onChange={(e) => set('baseUnit')(e.target.value)}
            slotProps={{ select: { native: true } }}
          >
            <option value="g">g</option>
            <option value="ml">ml</option>
          </TextField>
          {nutritionFields.map(([key, label]) => (
            <TextField
              key={key}
              type="number"
              label={label}
              value={fields[key]}
              onChange={(e) => set(key)(e.target.value)}
              slotProps={{ htmlInput: { min: 0, step: 'any' } }}
            />
          ))}
          <TextField
            type="number"
            label="Piece size"
            helperText={`${fields.baseUnit} per piece, optional`}
            value={fields.unitsPerPiece}
            onChange={(e) => set('unitsPerPiece')(e.target.value)}
            slotProps={{ htmlInput: { min: 0, step: 'any' } }}
          />
        </Box>
        {error && <Alert severity="error">{error}</Alert>}
        <Stack direction="row" spacing={1}>
          <Button type="submit" variant="contained" disabled={save.isPending}>
            Save
          </Button>
          <Button onClick={onDone}>Cancel</Button>
        </Stack>
      </Stack>
    </Paper>
  )
}
