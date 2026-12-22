using MealMath.Catalog.Contracts;

using Mediator;

using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[Route("api/v1/ingredients")]
public class IngredientsController(ISender sender) : ApiControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<IngredientDetails>> List([FromQuery] string? search, CancellationToken cancellationToken) =>
        await sender.Send(new ListIngredientsQuery(search), cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientDetails>> Get(Guid id, CancellationToken cancellationToken)
    {
        var ingredient = await sender.Send(new GetIngredientQuery(id), cancellationToken);

        return ingredient.IsSuccess ? ingredient.Value : Problem(ingredient.Error!);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientCreatedResponse>> Create(IngredientRequest request, CancellationToken cancellationToken)
    {
        var created = await sender.Send(
            new CreateIngredientCommand(request.Name, request.BaseUnit, request.Kcal, request.Protein, request.Carbs, request.Fat, request.UnitsPerPiece),
            cancellationToken);

        return created.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = created.Value }, new IngredientCreatedResponse(created.Value))
            : Problem(created.Error!);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, IngredientRequest request, CancellationToken cancellationToken)
    {
        var updated = await sender.Send(
            new UpdateIngredientCommand(id, request.Name, request.BaseUnit, request.Kcal, request.Protein, request.Carbs, request.Fat, request.UnitsPerPiece),
            cancellationToken);

        return updated.IsSuccess ? NoContent() : Problem(updated.Error!);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
    {
        var archived = await sender.Send(new ArchiveIngredientCommand(id), cancellationToken);

        return archived.IsSuccess ? NoContent() : Problem(archived.Error!);
    }
}

public record IngredientRequest(
    string Name,
    string BaseUnit,
    decimal Kcal,
    decimal Protein,
    decimal Carbs,
    decimal Fat,
    decimal? UnitsPerPiece);

public record IngredientCreatedResponse(Guid Id);
