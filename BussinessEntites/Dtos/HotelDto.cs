using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessEntites.Dtos
{
    public class HotelDto
    {
        public int Id { get; set; }

        public string HotelName { get; set; }

        public string Location { get; set; }

        public bool IsActive { get; set; }
    }
}
