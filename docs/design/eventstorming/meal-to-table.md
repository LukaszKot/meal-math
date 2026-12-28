# CrossPeak: Design-level EventStorming: Meal to table

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phases 9 to 11; pivotal events `EV-120`, `EV-135`), design spec F1–F6, F8, F9, F11–F15
**Jira**: PA-531 (epic PA-527)

Board: [`meal-to-table.storm`](meal-to-table.storm), rendered to [`meal-to-table.svg`](meal-to-table.svg).

This process covers the kitchen: recipes, planned meals, shopping, stock, cooking, eating and leftovers. It starts with an ingredient and ends with an eaten meal. Catering orders and reminders are in [catering](catering.md), and nutrition targets are in [daily-fuelling](daily-fuelling.md).

## Flow

1. The athlete adds ingredients (`CMD-71`) and recipes (`CMD-74`), then schedules meals (`CMD-77`).
2. A meal from a leftover reserves servings (`POL-38`). Changing, skipping or removing it releases them (`POL-39`).
3. Each day, `POL-43` looks ahead for missing ingredients and `POL-45` looks for food about to expire. The athlete generates a shopping list (`CMD-94`) and stocks up (`CMD-91`).
4. Cooking a meal (`CMD-81`) deducts the ingredients, earliest expiry first (`POL-41`), and turns spare servings into a leftover batch (`POL-42`).
5. Eating a meal (`CMD-82`) stores its nutrition snapshot and consumes a reserved leftover portion (`POL-40`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-71` | Add ingredient | Athlete | `AGG-Ingredient` | F1. The name is unique in the tenant, ignoring case. | `EV-110` Ingredient added |
| `CMD-72` | Update ingredient | Athlete | `AGG-Ingredient` | F1. The same name rule. The base unit can't change once a recipe or stock uses it. | `EV-111` Ingredient updated |
| `CMD-73` | Archive ingredient | Athlete | `AGG-Ingredient` | F1. Existing recipes and stock keep working. | `EV-112` Ingredient archived |
| `CMD-74` | Add recipe | Athlete | `AGG-Recipe` | F2. At least 1 serving. No archived ingredients. | `EV-113` Recipe added |
| `CMD-75` | Edit recipe | Athlete | `AGG-Recipe` | F2. Eaten meals keep their snapshot. A newly added ingredient can't be archived. | `EV-114` Recipe edited |
| `CMD-76` | Archive recipe | Athlete | `AGG-Recipe` | F3. If future planned meals use it, the athlete confirms that they are removed too, or cancels. | `EV-115` Recipe archived |
| `CMD-77` | Schedule meal | Athlete | `AGG-ScheduledMeal` | F4, F7. Date, slot, and one source: recipe, leftover or catering. A leftover needs enough free servings. | `EV-120` Meal scheduled |
| `CMD-78` | Change scheduled meal | Athlete | `AGG-ScheduledMeal` | F4. Only a `Planned` meal. | `EV-122` Scheduled meal changed |
| `CMD-79` | Skip meal | Athlete | `AGG-ScheduledMeal` | F4. Only a `Planned` meal. | `EV-123` Meal skipped |
| `CMD-80` | Remove scheduled meal | Athlete, or `POL-37` | `AGG-ScheduledMeal` | F3, F5. Only a `Planned` meal. | `EV-124` Scheduled meal removed |
| `CMD-81` | Cook meal | Athlete | `AGG-ScheduledMeal` | F6. Recipe meals only, once per meal. The batch size defaults to the recipe's servings and covers at least this meal's portion. | `EV-135` Meal cooked |
| `CMD-82` | Mark meal eaten | Athlete | `AGG-ScheduledMeal` | F6, F8. Only a `Planned` meal. Stores the nutrition snapshot of the portion. | `EV-141` Meal eaten |
| `CMD-83` | Revert meal to planned | Athlete | `AGG-ScheduledMeal` | F5. Only an `Eaten` meal. The snapshot is dropped. | `EV-143` Meal reverted to planned |
| `CMD-84` | Reserve leftover portion | `POL-38` | `AGG-CookedBatch` | F11. Reserved + consumed ≤ servings. When an eaten meal is reverted, its consumed portion becomes reserved again. | `EV-121` Leftover portion reserved |
| `CMD-85` | Release leftover portion | `POL-39` | `AGG-CookedBatch` | F5, F11. Frees what this meal had reserved. | `EV-125` Leftover portion released |
| `CMD-86` | Consume leftover portion | `POL-40` | `AGG-CookedBatch` | F11. Only what this meal had reserved. | `EV-142` Leftover portion consumed |
| `CMD-87` | Create leftover batch | `POL-42` | `AGG-CookedBatch` | F6, F11. Servings = batch size − this meal's portion, if more than 0. Expires after 3 days (tenant setting). | `EV-138` Leftover batch created |
| `CMD-88` | Change batch expiry | Athlete | `AGG-CookedBatch` | F11. Not before the cooked date. | `EV-186` Batch expiry changed |
| `CMD-89` | Discard leftover batch | Athlete | `AGG-CookedBatch` | F11, F13. Planned meals that use it are shown first and are removed with it. | `EV-187` Leftover batch discarded |
| `CMD-90` | Deduct ingredients | `POL-41` | `AGG-IngredientStock` | F6, F13. Earliest expiry first, lots without an expiry date last. Stock stops at 0. | `EV-136` Ingredients deducted, `EV-137` Stock ran short |
| `CMD-91` | Add inventory lot | Athlete | `AGG-IngredientStock` | F12, F13. Quantity above 0, in base units or pieces. | `EV-129` Inventory lot added |
| `CMD-92` | Adjust inventory lot | Athlete | `AGG-IngredientStock` | F13. Never below 0. | `EV-130` Inventory lot adjusted |
| `CMD-93` | Discard inventory lot | Athlete | `AGG-IngredientStock` | F13. | `EV-131` Inventory lot discarded |
| `CMD-94` | Generate shopping list | Athlete | `AGG-ShoppingList` | F12. Required minus usable stock, for a date range. Manual lines and ticks are kept. | `EV-126` Shopping list generated |
| `CMD-95` | Add shopping list item | Athlete | `AGG-ShoppingList` | F12. Free text or an ingredient. | `EV-127` Shopping list item added |
| `CMD-96` | Tick shopping list item | Athlete | `AGG-ShoppingList` | F12. An ingredient line offers `CMD-91` with its values filled in. | `EV-128` Shopping list item ticked |
| `CMD-97` | Project shortfall | `POL-43` | `AGG-KitchenReminder` | F14. Walks planned, uncooked recipe meals over the look-ahead, in date order. | `EV-132` Shortfall projected |
| `CMD-98` | Send shortfall reminder | `POL-44` | `AGG-KitchenReminder` | F14. Only when the shortfall is new or changed. | `EV-133` Shortfall reminder sent |
| `CMD-99` | Send expiry reminder | `POL-45` | `AGG-KitchenReminder` | F15. At most one per day. Says whether each item is already planned. | `EV-134` Expiry reminder sent |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-Ingredient` | Name, base unit, kcal and macros per 100 base units, piece size, archived flag | The name is unique per tenant, ignoring case. Nutrition values aren't negative. |
| `AGG-Recipe` | Name, description, servings, ingredient lines, archived flag | At least 1 serving. A line in pieces needs an ingredient with a piece size. |
| `AGG-ScheduledMeal` | Date, slot, source, portion, status, cooked flag, nutrition snapshot | Exactly one source. Portion above 0. A snapshot exists only while the meal is `Eaten`. |
| `AGG-CookedBatch` | Recipe, cooked date, servings, expiry, reservations per meal | Reserved + consumed never exceeds the servings. |
| `AGG-IngredientStock` | One per ingredient: its lots with quantity, expiry and added date | No lot is below 0. Deduction always takes the earliest expiry first. |
| `AGG-ShoppingList` | Date range, generated lines with the meals that need them, manual lines, ticks | Regenerating never removes a manual line or a tick. |
| `AGG-KitchenReminder` | One per tenant: last projected shortfall, last sent shortfall, last expiry reminder date | The same shortfall is never sent twice. |

### Lifecycles

`AGG-ScheduledMeal`. Being cooked is a flag, because cooking and eating are separate (F6).

```mermaid
stateDiagram-v2
  [*] --> Planned: CMD-77 Schedule meal / EV-120
  Planned --> Eaten: CMD-82 Mark meal eaten / EV-141
  Eaten --> Planned: CMD-83 Revert meal to planned / EV-143
  Planned --> Skipped: CMD-79 Skip meal / EV-123
  Planned --> [*]: CMD-80 Remove scheduled meal / EV-124
```

"Cooked and eaten" is a shortcut in the app that issues `CMD-81` and then `CMD-82`.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-37` | When a recipe is archived or a batch discarded, remove its planned meals | `EV-115` Recipe archived, `EV-187` Leftover batch discarded | `CMD-80` Remove scheduled meal |
| `POL-38` | When a meal uses a leftover, reserve its portion | `EV-120` Meal scheduled, `EV-122` Scheduled meal changed, `EV-143` Meal reverted to planned | `CMD-84` Reserve leftover portion |
| `POL-39` | When a leftover meal is dropped or changed, release its portion | `EV-122` Scheduled meal changed, `EV-123` Meal skipped, `EV-124` Scheduled meal removed | `CMD-85` Release leftover portion |
| `POL-40` | When a leftover meal is eaten, consume its portion | `EV-141` Meal eaten | `CMD-86` Consume leftover portion |
| `POL-41` | When a meal is cooked, deduct its ingredients | `EV-135` Meal cooked | `CMD-90` Deduct ingredients |
| `POL-42` | When a meal is cooked, keep the spare servings | `EV-135` Meal cooked | `CMD-87` Create leftover batch |
| `POL-43` | When the daily kitchen check is due, project shortfalls | `EV-188` Daily kitchen check due | `CMD-97` Project shortfall |
| `POL-44` | When a shortfall is new or changed, remind | `EV-132` Shortfall projected | `CMD-98` Send shortfall reminder |
| `POL-45` | When the daily kitchen check is due, remind about expiring food | `EV-188` Daily kitchen check due | `CMD-99` Send expiry reminder |

For a changed leftover meal, `POL-39` runs before `POL-38`.

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-20` | Recipes: total and per-serving nutrition | `EV-110`, `EV-111`, `EV-113`, `EV-114`, `EV-115` | Athlete, before `CMD-77` Schedule meal |
| `RM-21` | Recipe use: future meals that use a recipe | `EV-120`, `EV-122`, `EV-123`, `EV-124`, `EV-141` | Athlete, before `CMD-76` Archive recipe; `POL-37` |
| `RM-22` | Fridge: lots and leftover batches with free servings and expiry | `EV-121`, `EV-125`, `EV-129`, `EV-130`, `EV-131`, `EV-136`, `EV-138`, `EV-142`, `EV-186`, `EV-187` | Athlete, before `CMD-81` Cook meal; `POL-45` |
| `RM-23` | Day and week nutrition: a day's meals with planned, eaten and target totals, plus the week view (F8, F9) | `EV-114`, `EV-120`, `EV-122`, `EV-123`, `EV-124`, `EV-140`, `EV-141`, `EV-143`, `EV-147` | Athlete, before `CMD-82` Mark meal eaten |
| `RM-24` | Ingredient demand: uncooked planned recipe meals in date order, against usable stock | `EV-113`, `EV-114`, `EV-120`, `EV-122`, `EV-124`, `EV-129`, `EV-130`, `EV-131`, `EV-135`, `EV-136` | `POL-43`, Athlete before `CMD-94` Generate shopping list |

## External systems

None here. Reminders go out through `AGG-Notification`.

## Hotspots

None. These small points weren't in the spec, and the model fills them as follows:

- Skipping a leftover meal releases its portion, like removing it does.
- A leftover batch can be discarded, like an inventory lot.
- Reverting an eaten leftover meal turns its consumed portion back into a reserved one.
- Cooking can't be undone. Wrong stock is corrected with `CMD-92`.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-186` | Batch expiry changed | Athlete | F11 |
| `EV-187` | Leftover batch discarded | Athlete | F11, F13 |
| `EV-188` | Daily kitchen check due | Clock: daily, at the reminder time | F14, F15 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-71` | Add ingredient | F1, `EV-110` |
| `CMD-72` | Update ingredient | F1, `EV-111` |
| `CMD-73` | Archive ingredient | F1, `EV-112` |
| `CMD-74` | Add recipe | F2, `EV-113` |
| `CMD-75` | Edit recipe | F2, `EV-114` |
| `CMD-76` | Archive recipe | F3, `EV-115` |
| `CMD-77` | Schedule meal | F4, F7, `EV-120` |
| `CMD-78` | Change scheduled meal | F4, `EV-122` |
| `CMD-79` | Skip meal | F4, `EV-123` |
| `CMD-80` | Remove scheduled meal | F3, F5, `EV-124` |
| `CMD-81` | Cook meal | F6, `EV-135` |
| `CMD-82` | Mark meal eaten | F6, F8, `EV-141` |
| `CMD-83` | Revert meal to planned | F5, `EV-143` |
| `CMD-84` | Reserve leftover portion | F11, `EV-121` |
| `CMD-85` | Release leftover portion | F5, F11, `EV-125` |
| `CMD-86` | Consume leftover portion | F11, `EV-142` |
| `CMD-87` | Create leftover batch | F6, F11, `EV-138` |
| `CMD-88` | Change batch expiry | F11, `EV-186` |
| `CMD-89` | Discard leftover batch | F11, F13, `EV-187` |
| `CMD-90` | Deduct ingredients | F6, F13, `EV-136`, `EV-137` |
| `CMD-91` | Add inventory lot | F12, F13, `EV-129` |
| `CMD-92` | Adjust inventory lot | F13, `EV-130` |
| `CMD-93` | Discard inventory lot | F13, `EV-131` |
| `CMD-94` | Generate shopping list | F12, `EV-126` |
| `CMD-95` | Add shopping list item | F12, `EV-127` |
| `CMD-96` | Tick shopping list item | F12, `EV-128` |
| `CMD-97` | Project shortfall | F14, `EV-132` |
| `CMD-98` | Send shortfall reminder | F14, `EV-133` |
| `CMD-99` | Send expiry reminder | F15, `EV-134` |
| `POL-37` | When a recipe is archived or a batch discarded, remove its planned meals | `EV-115`, `EV-187` → `CMD-80` |
| `POL-38` | When a meal uses a leftover, reserve its portion | `EV-120`, `EV-122`, `EV-143` → `CMD-84` |
| `POL-39` | When a leftover meal is dropped or changed, release its portion | `EV-122`, `EV-123`, `EV-124` → `CMD-85` |
| `POL-40` | When a leftover meal is eaten, consume its portion | `EV-141` → `CMD-86` |
| `POL-41` | When a meal is cooked, deduct its ingredients | `EV-135` → `CMD-90` |
| `POL-42` | When a meal is cooked, keep the spare servings | `EV-135` → `CMD-87` |
| `POL-43` | When the daily kitchen check is due, project shortfalls | `EV-188` → `CMD-97` |
| `POL-44` | When a shortfall is new or changed, remind | `EV-132` → `CMD-98` |
| `POL-45` | When the daily kitchen check is due, remind about expiring food | `EV-188` → `CMD-99` |
| `RM-20` | Recipes | `EV-110`, `EV-111`, `EV-113`, `EV-114`, `EV-115` |
| `RM-21` | Recipe use | `EV-120`, `EV-122`, `EV-123`, `EV-124`, `EV-141` |
| `RM-22` | Fridge | `EV-121`, `EV-125`, `EV-129`, `EV-130`, `EV-131`, `EV-136`, `EV-138`, `EV-142`, `EV-186`, `EV-187` |
| `RM-23` | Day and week nutrition | `EV-114`, `EV-120`, `EV-122`, `EV-123`, `EV-124`, `EV-140`, `EV-141`, `EV-143`, `EV-147` |
| `RM-24` | Ingredient demand | `EV-113`, `EV-114`, `EV-120`, `EV-122`, `EV-124`, `EV-129`, `EV-130`, `EV-131`, `EV-135`, `EV-136` |
| `AGG-Ingredient` | Ingredient | `CMD-71`, `CMD-72`, `CMD-73` |
| `AGG-Recipe` | Recipe | `CMD-74`, `CMD-75`, `CMD-76` |
| `AGG-ScheduledMeal` | Scheduled meal | `CMD-77`, `CMD-78`, `CMD-79`, `CMD-80`, `CMD-81`, `CMD-82`, `CMD-83`, `CMD-103` |
| `AGG-CookedBatch` | Cooked batch | `CMD-84`, `CMD-85`, `CMD-86`, `CMD-87`, `CMD-88`, `CMD-89` |
| `AGG-IngredientStock` | Ingredient stock | `CMD-90`, `CMD-91`, `CMD-92`, `CMD-93` |
| `AGG-ShoppingList` | Shopping list | `CMD-94`, `CMD-95`, `CMD-96` |
| `AGG-KitchenReminder` | Kitchen reminder | `CMD-97`, `CMD-98`, `CMD-99` |
| `EV-186` | Batch expiry changed | F11 |
| `EV-187` | Leftover batch discarded | F11, F13 |
| `EV-188` | Daily kitchen check due | F14, F15 |
