using BussinessEntites.Interfaces;
using BussinessEntites.Models;
using BussinessEntites.Utils;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly IConnectionFactory _connectionFactory;
        public RestaurantRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<bool> AddRestaurant(Restaurant restaurant)
        {
            using (SqlConnection connection = _connectionFactory.RestaurantConnectionString())
            {
                using (SqlCommand command = new SqlCommand(SP_Names.AddRestaurant, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue(SP_Parameters.Restaurant_Name, restaurant.RestaurantName);
                    command.Parameters.AddWithValue(SP_Parameters.Restaurant_Location, restaurant.Location);
                    command.Parameters.AddWithValue(SP_Parameters.Restaurant_IsActive, restaurant.IsActive);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataSet dataSet = new DataSet();
                    adapter.Fill(dataSet, "Restaurants");
                }
            }
            return true;
        }

        public async Task<bool> DeleteRestaurant(int id)
        {
            var result = await GetRestaurantById(id);
            if (result.Id > 0)
            {
                using (SqlConnection con = _connectionFactory.RestaurantConnectionString())
                {
                    SqlCommand cmd = new SqlCommand(SP_Names.DeleteRestaurant, con);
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

        public async Task<Restaurant> GetRestaurantById(int id)
        {
            Restaurant restaurant = new Restaurant();

            using (SqlConnection con = _connectionFactory.RestaurantConnectionString())
            {
                SqlCommand cmd = new SqlCommand(SP_Names.GetRestaurantById, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(SP_Parameters.Id, id);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds, "Restaurant");
                foreach (DataRow row in ds.Tables["Restaurant"].Rows)
                {
                    restaurant.Id = Convert.ToInt32(row["Id"]);
                    restaurant.RestaurantName = Convert.ToString(row["RestaurantName"]);
                    restaurant.Location = Convert.ToString(row["Location"]);
                    restaurant.IsActive = Convert.ToBoolean(row["IsActive"]);
                }
            }
            return restaurant;

        }

        public Task<List<Restaurant>> GetRestaurants()
        {
            List<Restaurant> restaurants = new List<Restaurant>();
            using (SqlConnection con = _connectionFactory.RestaurantConnectionString())
            {
                SqlCommand cmd = new SqlCommand(SP_Names.GetAllRestaurants, con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds, "Restaurants");
                foreach (DataRow row in ds.Tables["Restaurants"].Rows)
                {
                    Restaurant restaurant = new Restaurant();
                    restaurant.Id = Convert.ToInt32(row["Id"]);
                    restaurant.RestaurantName = Convert.ToString(row["RestaurantName"]);
                    restaurant.Location = Convert.ToString(row["Location"]);
                    restaurant.IsActive = Convert.ToBoolean(row["IsActive"]);
                    restaurants.Add(restaurant);
                }
            }
            return Task.FromResult(restaurants);
        }

        public async Task<bool> UpdateRestaurant(Restaurant restaurant)
        {
            Restaurant? result = await GetRestaurantById(restaurant.Id);
            if (result.Id > 0)
            {
                using (SqlConnection con = _connectionFactory.RestaurantConnectionString())
                {
                    SqlCommand cmd = new SqlCommand(SP_Names.UpdateRestaurant, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue(SP_Parameters.Id, restaurant.Id);
                    cmd.Parameters.AddWithValue(SP_Parameters.Restaurant_Name, restaurant.RestaurantName);
                    cmd.Parameters.AddWithValue(SP_Parameters.Restaurant_Location, restaurant.Location);
                    cmd.Parameters.AddWithValue(SP_Parameters.Restaurant_IsActive, restaurant.IsActive);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                }
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
