namespace Restaurants.Domain.Exceptions;

public class NotFoundException(string resourceType, string resourceIdetifier)
    : Exception($"{resourceType} with id: {resourceIdetifier} doesn't exist")
{
}
