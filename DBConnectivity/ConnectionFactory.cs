using BussinessEntites.Interfaces;
using BussinessEntites.Utils;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBConnectivity
{
    public class ConnectionFactory : IConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public ConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public SqlConnection HotelConnectionString()
        {
            String connectionString = _configuration.GetConnectionString(ConnectionString.HotelConnectionString);
            return new SqlConnection(connectionString);
        }
    }
}
