import { useState } from 'react'
import { type Ingredient, useArchiveIngredient, useIngredients } from './api.ts'
import { IngredientForm } from './IngredientForm.tsx'

export function IngredientsPage() {
  const [search, setSearch] = useState('')
  const [editing, setEditing] = useState<Ingredient | 'new'>()
  const ingredients = useIngredients(search.trim())
  const archive = useArchiveIngredient()

  return (
    <section>
      <h2>Ingredients</h2>
      <input
        type="search"
        aria-label="Search ingredients"
        placeholder="Search"
        value={search}
        onChange={(e) => setSearch(e.target.value)}
      />
      <button onClick={() => setEditing('new')}>Add ingredient</button>
      {editing && (
        <IngredientForm
          key={editing === 'new' ? 'new' : editing.id}
          ingredient={editing === 'new' ? undefined : editing}
          onDone={() => setEditing(undefined)}
        />
      )}
      {ingredients.error && <p role="alert">{ingredients.error.message}</p>}
      {archive.error && <p role="alert">{archive.error.message}</p>}
      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>Per 100</th>
            <th>Kcal</th>
            <th>Protein</th>
            <th>Carbs</th>
            <th>Fat</th>
            <th>Piece</th>
            <th />
          </tr>
        </thead>
        <tbody>
          {ingredients.data?.map((ingredient) => (
            <tr key={ingredient.id}>
              <td>{ingredient.name}</td>
              <td>{ingredient.baseUnit}</td>
              <td>{ingredient.kcal}</td>
              <td>{ingredient.protein} g</td>
              <td>{ingredient.carbs} g</td>
              <td>{ingredient.fat} g</td>
              <td>
                {ingredient.unitsPerPiece === null
                  ? ''
                  : `${ingredient.unitsPerPiece} ${ingredient.baseUnit}`}
              </td>
              <td>
                <button aria-label={`Edit ${ingredient.name}`} onClick={() => setEditing(ingredient)}>
                  Edit
                </button>
                <button
                  aria-label={`Archive ${ingredient.name}`}
                  onClick={() => archive.mutate(ingredient.id)}
                >
                  Archive
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </section>
  )
}
