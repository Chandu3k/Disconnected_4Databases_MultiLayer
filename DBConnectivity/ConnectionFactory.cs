using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBConnectivity
{
    internal class ConnectionFactory
    {
<<<<<<< Updated upstream
=======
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

        public SqlConnection RestaurantConnectionString()
        {
            String connectionString = _configuration.GetConnectionString(ConnectionString.RestaurantConnectionString);
            return new SqlConnection(connectionString);
        }
>>>>>>> Stashed changes
    }
}
