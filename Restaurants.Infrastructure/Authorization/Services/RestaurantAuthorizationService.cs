using Microsoft.AspNetCore.Http;
using Restaurants.Application.Common;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Authorization.Services
{
    public class RestaurantAuthorizationService(IHttpContextAccessor httpContextAccessor) : IRestaurantAuthorizationService
    {
        public bool Authorize(Restaurant restaurant, ResourceOperation resourceOperation)
        {
            var user = httpContextAccessor.HttpContext?.User;
            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
            {
                return false;
            }
            if (resourceOperation == ResourceOperation.Create || resourceOperation == ResourceOperation.Read)
            {
                return true;
            }
            var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var isOwner = restaurant.OwnerId == userId;
            var isAdmin = user.IsInRole("Admin");
            return isOwner || isAdmin;
        }
    }
}