using System;
using System.Collections.Generic;
using System.Text;

namespace FlightManagement.Modules
{
    internal class Seat
    {
        public int SeatID { get; set; }
        public int FlightID { get; set; }
        public string SeatNumber { get; set; }
        public bool IsBooked { get; set; }
    }
}
