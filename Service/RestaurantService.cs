using AutoMapper;
using BussinessEntites.Dtos;
using BussinessEntites.Interfaces;
using BussinessEntites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;
        public RestaurantService(IRestaurantRepository restaurantRepository, IMapper mapper)
        {
           this. _restaurantRepository = restaurantRepository;
            this._mapper = mapper;
        }
        public async Task<bool> AddRestaurant(RestaurantDto restaurant)
        {
            Restaurant res=new Restaurant();
            _mapper.Map(restaurant, res); 
            var result = await _restaurantRepository.AddRestaurant(res);
            return result;

        }

        public async Task<bool> DeleteRestaurant(int id)
        {
            var result = await _restaurantRepository.DeleteRestaurant(id);
            return result;
        }

        public async Task<RestaurantDto> GetRestaurantById(int id)
        {
            var restaurant = await _restaurantRepository.GetRestaurantById(id);
            return _mapper.Map<RestaurantDto>(restaurant);
        }

        public async Task<List<RestaurantDto>> GetRestaurants()
        {
            var restaurants = await _restaurantRepository.GetRestaurants();
            return _mapper.Map<List<RestaurantDto>>(restaurants);
        }

        public async Task<bool> UpdateRestaurant(RestaurantDto restaurant)
        {
            Restaurant res = new Restaurant();
            _mapper.Map(restaurant, res);
            var result = await _restaurantRepository.UpdateRestaurant(res);
            return result;
        }
    }
}
