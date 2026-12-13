using oop01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string destinationCountry,
            decimal customsFee,
            string trackingCode,
            string description,
            float weight,
            float deliveryfee,
            DeliveryAddress destination)
            : base(destinationCountry, customsFee, trackingCode,
                   description, weight, deliveryfee, destination)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomFee}");
            Console.WriteLine("Priority Processing");
        }
    }
}
