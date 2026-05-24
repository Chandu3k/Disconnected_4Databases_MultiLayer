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
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _hotelRepository;

        public HotelService(IHotelRepository hotelRepository)
        {
            _hotelRepository = hotelRepository;
        }

        public async Task<bool> AddHotel(HotelDto hotel)
        {
            Hotel h = new Hotel();

            h.HotelName = hotel.HotelName;
            h.Location = hotel.Location;
            h.IsActive = hotel.IsActive;
            h.CreatedDate = DateTime.Now;

            var result = await _hotelRepository.AddHotel(h);

            return result;
        }

        public async Task<bool> DeleteHotel(int id)
        {
            var result = await _hotelRepository.DeleteHotel(id);

            return result;
        }

        public async Task<HotelDto> GetHotelById(int id)
        {
            var result = await _hotelRepository.GetHotelById(id);

            if (result == null)
            {
                return null;
            }

            HotelDto hotel = new HotelDto();

            hotel.Id = result.Id;
            hotel.HotelName = result.HotelName;
            hotel.Location = result.Location;
            hotel.IsActive = result.IsActive;

            return hotel;
        }

        public async Task<List<HotelDto>> GetHotels()
        {
            var result = await _hotelRepository.GetHotels();

            List<HotelDto> hotels = new List<HotelDto>();

            foreach (var item in result)
            {
                HotelDto hotel = new HotelDto();

                hotel.Id = item.Id;
                hotel.HotelName = item.HotelName;
                hotel.Location = item.Location;
                hotel.IsActive = item.IsActive;

                hotels.Add(hotel);
            }

            return hotels;
        }

        public async Task<bool> UpdateHotel(HotelDto hotel)
        {
            Hotel h = new Hotel();

            h.Id = hotel.Id;
            h.HotelName = hotel.HotelName;
            h.Location = hotel.Location;
            h.IsActive = hotel.IsActive;

            var result = await _hotelRepository.UpdateHotel(h);

            return result;
        }
    }
}

