using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IRestaurantsRepository
{
    Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken cancellationToken);
    Task<Restaurant?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<int> Create(Restaurant entity, CancellationToken cancellationToken);
    Task Delete(Restaurant entity, CancellationToken cancellationToken);

    Task SaveChanges(CancellationToken cancellationToken);
}