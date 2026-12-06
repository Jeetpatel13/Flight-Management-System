using System;
using System.Collections.Generic;
using System.Text;

namespace FlightManagement.Modules
{
    internal class Flight
    {
        public int FlightID { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime FlightDate { get; set; }
        public TimeSpan FlightTime { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
    }
}
