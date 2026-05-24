using BussinessEntites.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntites.Interfaces
{
    public interface IRestaurantService
    {
        Task<List<RestaurantDto>> GetRestaurants();
        Task<RestaurantDto> GetRestaurantById(int id);
        Task<bool> AddRestaurant(RestaurantDto restaurant);
        Task<bool> UpdateRestaurant(RestaurantDto restaurant);
        Task<bool> DeleteRestaurant(int id);
    }
}
