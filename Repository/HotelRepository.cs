using BussinessEntites.Interfaces;
using BussinessEntites.Models;
using BussinessEntites.Utils;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class HotelRepository : IHotelRepository
    {
        private readonly IConnectionFactory _connection;
        public HotelRepository(IConnectionFactory connection)
        {
            this._connection = connection;
        }
        public async Task<bool> AddHotel(Hotel hotel)
        {
            using (SqlConnection con = _connection.HotelConnectionString())
            {
                SqlCommand cmd = new SqlCommand(SP_Names.AddHotel, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(SP_Parameters.HotelName, hotel.HotelName);
                cmd.Parameters.AddWithValue(SP_Parameters.Location, hotel.Location);
                cmd.Parameters.AddWithValue(SP_Parameters.IsActive, hotel.IsActive);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
            }
            return true;

        }

        public async Task<bool> DeleteHotel(int id)
        {
            var result = await GetHotelById(id);
            if (result != null)
            {
                using (SqlConnection con = _connection.HotelConnectionString())
                {
                    SqlCommand cmd = new SqlCommand(SP_Names.DeleteHotel, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue(SP_Parameters.Id, id);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                }
                return true;
            }
            return false;
        }

        public async Task<Hotel> GetHotelById(int id)
        {
            Hotel hotel = new Hotel();
            using (SqlConnection con = _connection.HotelConnectionString())
            {
                SqlCommand cmd = new SqlCommand(SP_Names.GetHotelById, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(SP_Parameters.Id, id);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds, "Hotels");
                foreach (DataRow row in ds.Tables["Hotels"].Rows)
                {
                    hotel.Id = Convert.ToInt16(row["Id"]);
                    hotel.HotelName = Convert.ToString(row["HotelName"]);
                    hotel.Location = Convert.ToString(row["Location"]);
                    hotel.IsActive = Convert.ToBoolean(row["IsActive"]);
                }
                return hotel;
            }

        }



        public async Task<List<Hotel>> GetHotels()
        {
            List<Hotel> hotels = new List<Hotel>();

            using (SqlConnection con = _connection.HotelConnectionString())
            {
                SqlCommand cmd = new SqlCommand(SP_Names.GetAllHotels, con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds, "Hotels");
                foreach (DataRow row in ds.Tables["Hotels"].Rows)
                {
                    Hotel hotel = new Hotel();
                    hotel.Id = Convert.ToInt16(row["Id"]);
                    hotel.HotelName = Convert.ToString(row["HotelName"]);
                    hotel.Location = Convert.ToString(row["Location"]);
                    hotel.IsActive = Convert.ToBoolean(row["IsActive"]);
                    hotels.Add(hotel);
                }
            }
            return hotels;


        }

        public async Task<bool> UpdateHotel(Hotel hotel)
        {
            using (SqlConnection con = _connection.HotelConnectionString())
            {
                SqlCommand cmd = new SqlCommand(SP_Names.UpdateHotel, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(SP_Parameters.Id, hotel.Id);
                cmd.Parameters.AddWithValue(SP_Parameters.HotelName, hotel.HotelName);
                cmd.Parameters.AddWithValue(SP_Parameters.Location, hotel.Location);
                cmd.Parameters.AddWithValue(SP_Parameters.IsActive, hotel.IsActive);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
            }
            return true;
        }
    }
}

