import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useApi } from '../api.ts'

export type BaseUnit = 'g' | 'ml'

export interface Ingredient {
  id: string
  name: string
  baseUnit: BaseUnit
  kcal: number
  protein: number
  carbs: number
  fat: number
  unitsPerPiece: number | null
  archivedAt: string | null
}

export type IngredientInput = Omit<Ingredient, 'id' | 'archivedAt'>

const endpoint = '/api/v1/ingredients'
const ingredientsKey = ['ingredients']

export function useIngredients(search: string) {
  const api = useApi()
  return useQuery({
    queryKey: [...ingredientsKey, search],
    queryFn: () =>
      api<Ingredient[]>(search ? `${endpoint}?search=${encodeURIComponent(search)}` : endpoint),
  })
}

export function useSaveIngredient() {
  const api = useApi()
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ id, input }: { id?: string; input: IngredientInput }) =>
      api<unknown>(id ? `${endpoint}/${id}` : endpoint, {
        method: id ? 'PUT' : 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(input),
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ingredientsKey }),
  })
}

export function useArchiveIngredient() {
  const api = useApi()
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => api(`${endpoint}/${id}`, { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ingredientsKey }),
  })
}
