using oop01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal static class DeliveryHelper
    {
       public static  void  PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
}
