using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Driver
    {
        private int _driverId;
        private string _driverName;
        private string _phoneNumber;

        public Driver(int driverId,string DriverName,string PhoneNumber)
        {
            _driverId = driverId;
            _driverName = DriverName;   
            _phoneNumber = PhoneNumber; 
        }

    }
}
