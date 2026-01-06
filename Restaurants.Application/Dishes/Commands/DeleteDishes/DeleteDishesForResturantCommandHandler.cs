

using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.DeleteDishes;

public class DeleteDishesForResturantCommandHandler(ILogger<DeleteDishesForResturantCommandHandler> logger, IRestaurantsRepository restaurantsRepository, IDishesRepository dishesRepository) : IRequestHandler<DeleteDishesForResturantCommand>
{

    public async Task Handle(DeleteDishesForResturantCommand request, CancellationToken cancellationToken)
    {
        logger.LogWarning("Deleting All Dishes For Resturant with Id : {RestaurantId}", request.RestaurantId);

        var resturant = await restaurantsRepository.GetByIdAsync(request.RestaurantId, cancellationToken);

        if (resturant == null)
            throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());

        await dishesRepository.DeleteAllAsync(resturant.Dishes, cancellationToken);

    }
}
