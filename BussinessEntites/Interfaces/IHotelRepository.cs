using BussinessEntites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntites.Interfaces
{
    public interface IHotelRepository
    {
        Task<List<Hotel>> GetHotels();
        Task<Hotel> GetHotelById(int id);
        Task<bool> AddHotel(Hotel hotel);
        Task<bool> UpdateHotel(Hotel hotel);
        Task<bool> DeleteHotel(int id);
    }
}
