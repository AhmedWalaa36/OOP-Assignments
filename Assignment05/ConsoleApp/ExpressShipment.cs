using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;


        public ExpressShipment(decimal extraFee, string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                                : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public decimal ExtraFee
        {
            get
            {
                return _extraFee;
            }
            set
            {
                if (value > 0)
                {
                    _extraFee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return (_deliveryFee + (_weight * 5)) + _extraFee;
            }
        }

        public string GetTrackingStatus()
        {

            return ($"Shipment {TrackingCode} is {Status}");

        }
        public decimal CalculateInsurance()
        {
            return 8 * EstimatedCost / 100;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_trackingCode}");
            Console.WriteLine($"Description: {_description}");
            Console.WriteLine($"Weight: {_weight}");
            Console.WriteLine($"Delivery Fee: {_deliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Extra Fee : {_extraFee}");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
        }
        //public override Shipment CopyShipment()
        //{
        //    ExpressShipment copy = new ExpressShipment(ExtraFee, TrackingCode, Description, Weight, DeliveryFee, Destination);
        //    return copy;
        //}
    }
}
