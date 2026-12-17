using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Classes
{
    internal class Driver
    {
        private int _driverId;
        private string _fullName;
        private string _phoneNumber;

        public int DriverId
        {
            get => _driverId;
            private set
            {
                if (value > 0)
                {
                    _driverId = value;
                }
            }
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _fullName = value;
                }
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _phoneNumber = value;
                }
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            _driverId = driverId > 0 ? driverId : 1;
            _fullName = !string.IsNullOrWhiteSpace(fullName) ? fullName : "Unknown Driver";
            _phoneNumber = !string.IsNullOrWhiteSpace(phoneNumber) ? phoneNumber : "Unknown";
        }
    }
}
