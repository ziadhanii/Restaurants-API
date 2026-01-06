using MediatR;
using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Dishes.Commands.DeleteDishes;

public class DeleteDishesForResturantCommand(int RestaurantId) : IRequest
{
    public int RestaurantId { get; } = RestaurantId;

}

