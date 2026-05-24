using BussinessEntites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntites.Interfaces
{
    public interface IRestaurantRepository
    {
        Task<List<Restaurant>> GetRestaurants();
        Task<Restaurant> GetRestaurantById(int id);
        Task<bool> AddRestaurant(Restaurant restaurant);
        Task<bool> UpdateRestaurant(Restaurant restaurant);
        Task<bool> DeleteRestaurant(int id);
    }
}
