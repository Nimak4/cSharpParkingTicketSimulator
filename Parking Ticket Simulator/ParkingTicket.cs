using System;
using System.Collections.Generic;
using System.Text;

namespace Parking_Ticket_Simulator
{
    internal class ParkingTicket
    {
        // Responsibilities:
        // - Report the make, model, color, and license number of the illegally parked car.
        // - Report the amount of the fine, which is $25 for the first hour or part of an hour that the car is illegally parked,
        //   plus $10 for every additional hour or part of an hour that the car is illegally parked.
        // - Report the name and badge number of the police officer issuing the ticket.
        private const decimal _baseFine = 25.00m;
        private const decimal _fineHourlyAddition = 10.00m;

        private ParkedCar _car { get; } // ParkedCar has the make, model, color & license
        private PoliceOfficer _officer { get; } // PoliceOfficer has the officer's name & badge number
        public decimal _fineAmount { get; }

        public ParkingTicket(ParkedCar car, PoliceOfficer officer, int minutesOverdue)
        {
            _car = car;
            _officer = officer;
            _fineAmount = CalculateFine(minutesOverdue);
        }

        private decimal CalculateFine(int minutesOverdue)
        {
            int hoursOverdue = (minutesOverdue / 60);

            decimal totalFine = _baseFine;

            if (hoursOverdue > 1)
            {
                totalFine += (hoursOverdue - 1) * _fineHourlyAddition;
            }
            return totalFine;

        }
    }
}
