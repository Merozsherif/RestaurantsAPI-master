using Restaurants.Domain.Contants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Common
{
    public interface IRestaurantAuthorizationService
    {
        bool Authorize(Restaurant restaurant, ResourceOperation resourceOperation);
    }
}