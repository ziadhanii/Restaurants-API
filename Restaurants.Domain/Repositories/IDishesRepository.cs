using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IDishesRepository
{
    Task<IEnumerable<Dish>> GetAllByRestaurantIdAsync(int restaurantId, CancellationToken cancellationToken);
    Task<Dish?> GetByIdAsync(int dishId, CancellationToken cancellationToken);
    Task<int> CreateAsync(Dish entity, CancellationToken cancellationToken);
    Task DeleteAllAsync(IEnumerable<Dish> entities, CancellationToken cancellationToken);
    Task UpdateAsync(Dish entity, CancellationToken cancellationToken);

}
