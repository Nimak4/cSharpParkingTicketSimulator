using System;
using System.Collections.Generic;
using System.Text;

namespace Parking_Ticket_Simulator
{
    internal class PoliceOfficer
    {
        // Responsibilities: 
        // - Know the police officer’s name and badge number
        // - Examine a ParkedCar object and a ParkingMeter object, and determine whether the car’s time has expired.
        // - Issue a parking ticket (generate a ParkingTicket object) if the car's time has expired.
        private string _name { get; }
        private int _badgeNumber { get; }

        public PoliceOfficer(string name, int badgeNumber)
        {
            _name = name;
            _badgeNumber = badgeNumber;
        }

        public ParkingTicket ExamineCar(ParkedCar car, ParkingMeter meter)
        {
            int minutesOverdue = car._minsParked - meter._minsPurchased;
            if (minutesOverdue > 0)
            {
                return new ParkingTicket(car, this, minutesOverdue);
            }
            else
            {
                return null; // might work??
            }
        }
    }
}
