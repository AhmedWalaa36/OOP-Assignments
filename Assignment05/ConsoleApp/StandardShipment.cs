using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _estimatedCost;
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                                : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost { get { return (_deliveryFee + (_weight * 5)); } }

        public string GetTrackingStatus()
        {

            return ($"Shipment {TrackingCode} is {Status}");

        }
        public decimal CalculateInsurance()
        {
            return 5 * EstimatedCost / 100;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_trackingCode}");
            Console.WriteLine($"Description: {_description}");
            Console.WriteLine($"Weight: {_weight}");
            Console.WriteLine($"Delivery Fee: {_deliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
        }
        //public override Shipment CopyShipment()
        //{
        //    StandardShipment copy = new StandardShipment(TrackingCode, Description, Weight, DeliveryFee, Destination);
        //    return copy;
        //}



    }
}
