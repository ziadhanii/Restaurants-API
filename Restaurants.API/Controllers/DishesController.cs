using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;

namespace Restaurants.API.Controllers;

[Route("api/Restaurants/{RestaurantId}/[Controller]")]
[ApiController]
public class DishesController(IMediator mediator) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateDish([FromRoute] int RestaurantId, [FromBody] CreateDishCommand command)
    {
        command.RestaurantId = RestaurantId;
        await mediator.Send(command);
        return CreatedAtAction(nameof(CreateDish), new { RestaurantId }, null);
    }

}
