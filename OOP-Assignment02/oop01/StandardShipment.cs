using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop01
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, float weight, float deliveryfee, DeliveryAddress destination) 
            : base(trackingCode, description, weight, deliveryfee, destination) { }
    }
}
