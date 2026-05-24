using BussinessEntites.Dtos;
using BussinessEntites.Interfaces;
using BussinessEntites.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADO.Net_DisConnected.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurentController : ControllerBase
    {

        private readonly IRestaurantService _service;
        public RestaurentController(IRestaurantService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("GetRestaurants")]
        public async Task<IActionResult> GetAllRestaurants()
        {
            try
            {
                var restaurants = await _service.GetRestaurants();
                if (restaurants == null || !restaurants.Any())
                    return StatusCode(StatusCodes.Status404NotFound, "No restaurants found");
                return StatusCode(StatusCodes.Status200OK, restaurants);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }
        [HttpGet]
        [Route("GetRestaurantById/{id}")]
        public async Task<IActionResult> GetRestaurantById(int id)
        {
            try
            {
                var restaurant = await _service.GetRestaurantById(id);
                if (restaurant == null)
                    return StatusCode(StatusCodes.Status404NotFound, "Restaurant not found");
                return StatusCode(StatusCodes.Status200OK, restaurant);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }

        [HttpPost]
        [Route("AddRestaurant")]
        public async Task<IActionResult> AddRestaurant([FromBody] RestaurantDto restaurant)
        {
            try
            {
                await _service.AddRestaurant(restaurant);
                return StatusCode(StatusCodes.Status201Created, "Restaurant added successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }

        [HttpPut]
        [Route("UpdateRestaurant")]
        public async Task<IActionResult> UpdateRestaurant([FromBody] RestaurantDto restaurant)
        {
            try
            {
                if (!ModelState.IsValid)
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState);

                var result = await _service.UpdateRestaurant(restaurant);

                if (!result)
                    return StatusCode(StatusCodes.Status404NotFound, "Restaurant not found");

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }

        }

        [HttpDelete]
        [Route("DeleteRestaurant/{id}")]
        public async Task<IActionResult> DeleteRestaurant( int id)
        {
            try
            {
                var result = await _service.DeleteRestaurant(id);
                if (!result)
                    return StatusCode(StatusCodes.Status404NotFound, "Restaurant not found");
                return StatusCode(StatusCodes.Status200OK, "Restaurant deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }
    }
}
