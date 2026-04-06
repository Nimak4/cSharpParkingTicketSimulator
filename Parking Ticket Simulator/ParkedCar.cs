using System;
using System.Collections.Generic;
using System.Text;

namespace Parking_Ticket_Simulator
{
    internal class ParkedCar
    {
        // Responsibilities:
        // - Know the car’s make, model, color, license number, and the number of minutes that the car has been parked.

        // Getting make, model, color, license, and minutes parked
        private string _make { get; }
        private string _model { get; }
        private string _color { get; }
        private string _licenseNum { get; }
        public int _minsParked { get; }

        public ParkedCar(string make, string model, string color, string licenseNum, int minsParked)
        {
            _make = make;
            _model = model;
            _color = color;
            _licenseNum = licenseNum;
            _minsParked = minsParked;
        }
    }
}
