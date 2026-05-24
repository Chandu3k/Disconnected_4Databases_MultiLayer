using BussinessEntites.Dtos;
using BussinessEntites.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace ADO.Net_DisConnected.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class HotelController : ControllerBase
    {
        private readonly IHotelService _service;

        public HotelController(IHotelService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("GetHotels")]
        public async Task<IActionResult> GetAllHotels()
        {
            try
            {
                var hotels = await _service.GetHotels();

                if (hotels == null || !hotels.Any())
                    return StatusCode(StatusCodes.Status404NotFound, "No hotels found");

                return StatusCode(StatusCodes.Status200OK, hotels);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetHotelsById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
                return StatusCode(StatusCodes.Status400BadRequest, "Invalid ID");

            try
            {
                var hotel = await _service.GetHotelById(id);

                if (hotel == null)
                    return StatusCode(StatusCodes.Status404NotFound, "Hotel not found");

                return StatusCode(StatusCodes.Status200OK, hotel);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }

        [HttpPost]
        [Route("AddHotel")]
        public async Task<IActionResult> Post([FromBody] HotelDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState);

                var result = await _service.AddHotel(dto);

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }

        [HttpPut]
        [Route("UpdateHotel")]
        public async Task<IActionResult> Put([FromBody] HotelDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState);

                var result = await _service.UpdateHotel(dto);

                if (result == null)
                    return StatusCode(StatusCodes.Status404NotFound, "Hotel not found");

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal Server Error : {ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteHotel/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return StatusCode(StatusCodes.Status400BadRequest, "Invalid ID");

            try
            {
                var result = await _service.DeleteHotel(id);

                if (!result)
                    return StatusCode(StatusCodes.Status404NotFound, "Hotel not found");

                return StatusCode(StatusCodes.Status200OK, "Deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error : {ex.Message}");
            }
        }

    }

}

