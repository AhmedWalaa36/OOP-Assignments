using System;
using oop01;

namespace ConsoleApp1
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 9); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("=============== Completed Shipment =================");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight}");
            Console.WriteLine($"Delivery Fee : {DeliveryFee}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine("================================");
        }
    }
}