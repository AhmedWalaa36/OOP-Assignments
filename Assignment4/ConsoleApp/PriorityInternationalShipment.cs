using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string destinationCountry, decimal customsFee, string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                        : base(destinationCountry, customsFee, trackingCode, description, weight, deliveryFee, destination) { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Report Generated from priority international shipment");
        }

    }
}
