using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal partial class Shipment
    {
        public string Status { get; set; }
        public string GetTrackingStatus() { return Status; }

        public partial void OnTrackingStatusChanged(string newStatus);
        
        public void UpdateTrackingStatus(string newStatus)
        {
           OnTrackingStatusChanged(newStatus);
        }
    }
}
