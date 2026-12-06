using System;
using System.Collections.Generic;
using System.Text;

namespace FlightManagement.Modules
{
    internal class Booking
    {
        public int BookingID { get; set; }
        public int UserID { get; set; }
        public int FlightID { get; set; }
        public int SeatID { get; set; }
        public string ConfirmationNumber { get; set; }
        public string Status { get; set; }
    }
}
