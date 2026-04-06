using System;
using System.Collections.Generic;
using System.Text;

namespace Parking_Ticket_Simulator
{
    internal class ParkingMeter
    {
        // Responsibilities:
        // - Know the number of minutes of parking time that has been purchased.
        public int _minsPurchased { get; }

        public ParkingMeter(int  minsPurchased)
        {
            _minsPurchased = minsPurchased;
        }
    }
}
