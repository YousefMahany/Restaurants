
namespace Restaurants.Domain.Exceptions;

public class NotFoundException(string resourceType , string resourceIdentifier)
    : Exception($"{resourceType} With Id: {resourceIdentifier} Doesn't Exist")
{
}
