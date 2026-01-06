using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repositories;


public class DishesRepository(RestaurantsDbContext dbContext) : IDishesRepository
{

    public async Task<IEnumerable<Dish>> GetAllByRestaurantIdAsync(int restaurantId, CancellationToken cancellationToken)
        => await dbContext.Dishes
            .Where(d => d.RestaurantId == restaurantId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<Dish?> GetByIdAsync(int dishId, CancellationToken cancellationToken)
        => await dbContext.Dishes
            .FirstOrDefaultAsync(d => d.Id == dishId , cancellationToken);

    public async Task<int> CreateAsync(Dish entity, CancellationToken cancellationToken)
    {
        dbContext.Dishes.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(Dish entity, CancellationToken cancellationToken)
    {
        dbContext.Dishes.Update(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAllAsync(IEnumerable<Dish> entities, CancellationToken cancellationToken)
    {
        dbContext.Dishes.RemoveRange(entities);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
