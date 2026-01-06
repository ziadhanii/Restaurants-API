using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Restaurants.Infrastructure.Repositories;

internal class RestaurantsRepository(RestaurantsDbContext dbContext)
    : IRestaurantsRepository
{
    public async Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken cancellationToken)
             => await dbContext
            .Restaurants
            .Include(r => r.Dishes).ToListAsync(cancellationToken);


    public async Task<Restaurant?> GetByIdAsync(int id , CancellationToken cancellationToken) =>
             await dbContext.Restaurants
            .Include(r => r.Dishes)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<int> Create(Restaurant entity , CancellationToken cancellationToken)
    {
        dbContext.Restaurants.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task Delete(Restaurant entity ,CancellationToken cancellationToken)
    {
        dbContext.Restaurants.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChanges(CancellationToken cancellationToken) => await dbContext.SaveChangesAsync(cancellationToken);
}