using oop01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal sealed class CompletedShipment :Shipment
    {
        public CompletedShipment(string trackingCode, string description, float weight, float deliveryfee, DeliveryAddress destination)
                                : base(trackingCode, description, weight, deliveryfee, destination) { }
    }
}
