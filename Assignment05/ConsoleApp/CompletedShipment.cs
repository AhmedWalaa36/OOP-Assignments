//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp
//{
//    internal sealed class CompletedShipment : Shipment
//    {
//        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
//                        : base(trackingCode, description, weight, deliveryFee, destination) { }

//        public override decimal EstimatedCost { get { return (_deliveryFee + (_weight * 5)); } }

//        public override void PrintShipment()
//        {
//            Console.WriteLine($"Tracking Code: {_trackingCode}");
//            Console.WriteLine($"Description: {_description}");
//            Console.WriteLine($"Weight: {_weight}");
//            Console.WriteLine($"Delivery Fee: {_deliveryFee}");
//            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
//            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
//        }
//    }
//}
