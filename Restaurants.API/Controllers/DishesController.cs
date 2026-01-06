using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Application.Dishes.Commands.DeleteDishes;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Application.Dishes.Queries.GetAllDishes;
using Restaurants.Application.Dishes.Queries.GetDishById;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId}/dishes")]
public class DishesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DishDto>>> GetAllForRestaurant(
        [FromRoute] int restaurantId,
        CancellationToken cancellationToken)
    {
        var dishes = await mediator.Send(
            new GetDishesForRestaurantQuery(restaurantId),
            cancellationToken);

        return Ok(dishes);
    }

    [HttpGet("{dishId}")]
    public async Task<ActionResult<DishDto>> GetByIdForRestaurant(
        [FromRoute] int restaurantId,
        [FromRoute] int dishId,
        CancellationToken cancellationToken)
    {
        var dish = await mediator.Send(
            new GetDishByIdForRestaurantQuery(restaurantId, dishId),
            cancellationToken);

        return Ok(dish);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDish(
        [FromRoute] int restaurantId,
        [FromBody] CreateDishCommand command,
        CancellationToken cancellationToken)
    {
        command.RestaurantId = restaurantId;

        var dishId =await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByIdForRestaurant), new { restaurantId, dishId }, null);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAllDishes(
        [FromRoute] int restaurantId,
        CancellationToken cancellationToken)
    {
        await mediator.Send(
            new DeleteDishesForResturantCommand(restaurantId),
            cancellationToken);

        return NoContent();
    }
}
