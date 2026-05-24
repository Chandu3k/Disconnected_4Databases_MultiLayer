using BussinessEntites.Dtos;
using BussinessEntites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntites.Interfaces
{
    public interface IHotelService
    {
        Task<List<HotelDto>> GetHotels();
        Task<HotelDto> GetHotelById(int id);
        Task<bool> AddHotel(HotelDto hotel);
        Task<bool> UpdateHotel(HotelDto hotel);
        Task<bool> DeleteHotel(int id);
    }
}
