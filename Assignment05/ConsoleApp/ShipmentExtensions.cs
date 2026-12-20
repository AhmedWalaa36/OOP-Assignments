using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return shipment.TrackingCode +"|"+ shipment.GetType() + "|" + shipment.Weight + "|" + shipment.Status;
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment.Status== "Delivered")
            {
                return true;
            }

            return false;
            
        }

    }
}
