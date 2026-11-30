namespace OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1

            #region Q1
            //(a) create a new object and the new value assign to it
            //the original strut till remain
            //(b) the variable in customer class changes
            #endregion

            #region Q2
            //(a) all fields public any one can access them from outside the class
            // no set and get propirties
            //(b) its applay encapsulation so only we can modify fields from inside the struct from its propirties
            #endregion
            #endregion

            #region part2

            #region Q1
            DeliveryAddress DA1 = new DeliveryAddress("cairo", "str", 1);

            DeliveryAddress DA2 = DA1;

            DA2.ChangeAddress("Alex", "str", 2);

            Console.WriteLine(DA1.GetFullAddress());
            Console.WriteLine(DA2.GetFullAddress());
            #endregion

            #region Q2
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                float weight = float.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                float deliveryFee = float.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                bool result = center.AddShipment(shipment);

                Console.WriteLine(result ? "Shipment added successfully" : "Failed to add shipment");
            }


            Console.WriteLine("\nAll Shipments:");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }


            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            Console.WriteLine("\nStruct Copy Demonstration:");

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Nasr City", 10);

            DeliveryAddress address2 = address1;

            address2.ChangeAddress("Alexandria", "Miami", 20);

            Console.WriteLine("Original: " + address1.GetFullAddress());
            Console.WriteLine("Copy: " + address2.GetFullAddress());
        }

        #endregion

        #endregion
    }
}

